package com.example.tasks

import android.app.DatePickerDialog
import android.app.TimePickerDialog
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyColumn
import androidx.compose.foundation.lazy.items
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.unit.dp
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import java.time.LocalDate
import java.time.format.DateTimeFormatter

fun fmt(d: LocalDate): String = d.format(DateTimeFormatter.ofPattern("dd.MM.yyyy"))

@Composable
fun App(vm: Vm, modifier: Modifier) {
    val nav = rememberNavController()
    val state by vm.state.collectAsState()

    NavHost(nav, startDestination = "list", modifier = modifier) {
        composable("list") {
            ListScreen(vm, state, onAdd = { nav.navigate("edit/0") }, onOpen = { nav.navigate("info/$it") })
        }
        composable("info/{id}") { entry ->
            val id = entry.arguments?.getString("id")?.toInt() ?: 0
            val flow = remember(id) { vm.task(id) }
            val task by flow.collectAsState(null)
            val t = task
            Column(Modifier.padding(16.dp)) {
                Button(onClick = { nav.popBackStack() }) { Text("Назад") }
                if (t != null) {
                    Text(t.title, style = MaterialTheme.typography.headlineMedium)
                    Text(fmt(LocalDate.ofEpochDay(t.date)) + " " + t.time)
                    Text(t.text)
                    Row {
                        Button(onClick = { nav.navigate("edit/$id") }) { Text("Изменить") }
                        Spacer(Modifier.width(8.dp))
                        Button(onClick = {
                            vm.delete(t)
                            nav.popBackStack("list", false)
                        }) { Text("Удалить") }
                    }
                }
            }
        }
        composable("edit/{id}") { entry ->
            val id = entry.arguments?.getString("id")?.toInt() ?: 0
            val flow = remember(id) { vm.task(id) }
            val task by flow.collectAsState(null)
            // для новой задачи task всегда null
            if (id == 0 || task != null) {
                EditScreen(task, state.date, onSave = {
                    vm.save(it)
                    nav.popBackStack()
                }, onCancel = { nav.popBackStack() })
            }
        }
    }
}

@Composable
fun ListScreen(vm: Vm, state: State, onAdd: () -> Unit, onOpen: (Int) -> Unit) {
    val context = LocalContext.current
    val date = state.date

    Column(Modifier.fillMaxSize().padding(16.dp)) {
        Row(verticalAlignment = Alignment.CenterVertically) {
            Button(onClick = { vm.setDate(date.minusDays(1)) }, enabled = date > LocalDate.now()) {
                Text("<")
            }
            TextButton(onClick = {
                DatePickerDialog(context, { _, y, m, d ->
                    vm.setDate(LocalDate.of(y, m + 1, d))
                }, date.year, date.monthValue - 1, date.dayOfMonth).show()
            }) { Text(fmt(date)) }
            Button(onClick = { vm.setDate(date.plusDays(1)) }) { Text(">") }
        }
        Row {
            TextButton(onClick = { vm.setSort("up") }) { Text(if (state.sort == "up") "[дата ↑]" else "дата ↑") }
            TextButton(onClick = { vm.setSort("down") }) { Text(if (state.sort == "down") "[дата ↓]" else "дата ↓") }
            TextButton(onClick = { vm.setSort("abc") }) { Text(if (state.sort == "abc") "[А-Я]" else "А-Я") }
        }
        Row(verticalAlignment = Alignment.CenterVertically) {
            Checkbox(checked = state.all, onCheckedChange = { vm.setAll(it) })
            Text("все даты")
        }
        Button(onClick = onAdd) { Text("Добавить") }

        LazyColumn {
            items(state.list) { t ->
                Column(Modifier.fillMaxWidth().clickable { onOpen(t.id) }.padding(8.dp)) {
                    Text(t.title, style = MaterialTheme.typography.titleLarge)
                    Text(fmt(LocalDate.ofEpochDay(t.date)) + " " + t.time)
                    HorizontalDivider()
                }
            }
        }
    }
}

@Composable
fun EditScreen(task: Task?, day: LocalDate, onSave: (Task) -> Unit, onCancel: () -> Unit) {
    val context = LocalContext.current
    var title by rememberSaveable { mutableStateOf(task?.title ?: "") }
    var text by rememberSaveable { mutableStateOf(task?.text ?: "") }
    var date by rememberSaveable { mutableStateOf(task?.date ?: day.toEpochDay()) }
    var time by rememberSaveable { mutableStateOf(task?.time ?: "12:00") }

    Column(Modifier.padding(16.dp)) {
        OutlinedTextField(title, { title = it }, label = { Text("Название") })
        OutlinedTextField(text, { text = it }, label = { Text("Описание") })
        TextButton(onClick = {
            val d = LocalDate.ofEpochDay(date)
            DatePickerDialog(context, { _, y, m, dd ->
                date = LocalDate.of(y, m + 1, dd).toEpochDay()
            }, d.year, d.monthValue - 1, d.dayOfMonth).show()
        }) { Text("Дата: " + fmt(LocalDate.ofEpochDay(date))) }
        TextButton(onClick = {
            TimePickerDialog(context, { _, h, m ->
                time = "%02d:%02d".format(h, m)
            }, time.substring(0, 2).toInt(), time.substring(3).toInt(), true).show()
        }) { Text("Время: $time") }
        Row {
            Button(
                onClick = { onSave(Task(task?.id ?: 0, title, text, date, time)) },
                enabled = title.isNotBlank()
            ) { Text("Сохранить") }
            Spacer(Modifier.width(8.dp))
            TextButton(onClick = onCancel) { Text("Отмена") }
        }
    }
}
