package com.example.tasks

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import kotlinx.coroutines.flow.SharingStarted
import kotlinx.coroutines.flow.combine
import kotlinx.coroutines.flow.stateIn
import kotlinx.coroutines.launch
import java.time.LocalDate

data class State(
    val list: List<Task> = emptyList(),
    val date: LocalDate = LocalDate.now(),
    val sort: String = "up",
    val all: Boolean = false
)

class Vm(private val repo: Repo) : ViewModel() {
    private val all = kotlinx.coroutines.flow.MutableStateFlow(false)

    val state = combine(repo.tasks, repo.date, repo.sort, all) { tasks, d, sort, showAll ->
        val date = if (d == null) LocalDate.now() else LocalDate.ofEpochDay(d)
        var list = if (showAll) tasks else tasks.filter { it.date == date.toEpochDay() }
        list = when (sort) {
            "down" -> list.sortedWith(compareBy<Task> { it.date }.thenBy { it.time }.reversed())
            "abc" -> list.sortedBy { it.title.lowercase() }
            else -> list.sortedWith(compareBy<Task> { it.date }.thenBy { it.time })
        }
        State(list, date, sort, showAll)
    }.stateIn(viewModelScope, SharingStarted.WhileSubscribed(5000), State())

    fun task(id: Int) = repo.get(id)

    fun setDate(d: LocalDate) = viewModelScope.launch { repo.saveDate(d.toEpochDay()) }

    fun setSort(s: String) = viewModelScope.launch { repo.saveSort(s) }

    fun setAll(v: Boolean) {
        all.value = v
    }

    fun save(t: Task) = viewModelScope.launch { repo.save(t) }

    fun delete(t: Task) = viewModelScope.launch { repo.delete(t) }
}
