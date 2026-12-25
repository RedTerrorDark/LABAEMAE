package com.example.tasks

import androidx.room.*
import kotlinx.coroutines.flow.Flow

@Entity
data class Task(
    @PrimaryKey(autoGenerate = true) val id: Int = 0,
    val title: String,
    val text: String,
    val date: Long,
    val time: String
)

@Dao
interface TaskDao {
    @Query("SELECT * FROM Task")
    fun getAll(): Flow<List<Task>>

    @Query("SELECT * FROM Task WHERE id = :id")
    fun get(id: Int): Flow<Task?>

    @Insert
    suspend fun add(t: Task)

    @Update
    suspend fun update(t: Task)

    @Delete
    suspend fun delete(t: Task)
}

@Database(entities = [Task::class], version = 1, exportSchema = false)
abstract class Db : RoomDatabase() {
    abstract fun dao(): TaskDao
}
