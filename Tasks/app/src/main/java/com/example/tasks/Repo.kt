package com.example.tasks

import androidx.datastore.core.DataStore
import androidx.datastore.preferences.core.*
import kotlinx.coroutines.flow.map

val DATE = longPreferencesKey("date")
val SORT = stringPreferencesKey("sort")

class Repo(private val dao: TaskDao, private val store: DataStore<Preferences>) {
    val tasks = dao.getAll()
    val date = store.data.map { it[DATE] }
    val sort = store.data.map { it[SORT] ?: "up" }

    fun get(id: Int) = dao.get(id)

    suspend fun save(t: Task) {
        if (t.id == 0) dao.add(t) else dao.update(t)
    }

    suspend fun delete(t: Task) = dao.delete(t)

    suspend fun saveDate(d: Long) {
        store.edit { it[DATE] = d }
    }

    suspend fun saveSort(s: String) {
        store.edit { it[SORT] = s }
    }
}
