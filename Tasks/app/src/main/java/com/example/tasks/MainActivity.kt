package com.example.tasks

import android.content.Context
import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.viewModels
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.safeDrawingPadding
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.ui.Modifier
import androidx.datastore.preferences.preferencesDataStore
import androidx.lifecycle.viewmodel.initializer
import androidx.lifecycle.viewmodel.viewModelFactory
import androidx.room.Room

val Context.dataStore by preferencesDataStore("settings")

class MainActivity : ComponentActivity() {
    private val vm: Vm by viewModels {
        viewModelFactory {
            initializer {
                val db = Room.databaseBuilder(applicationContext, Db::class.java, "tasks.db").build()
                Vm(Repo(db.dao(), applicationContext.dataStore))
            }
        }
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            MaterialTheme {
                Surface(Modifier.fillMaxSize()) {
                    App(vm, Modifier.safeDrawingPadding())
                }
            }
        }
    }
}
