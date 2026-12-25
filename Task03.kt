fun main() {
    val a = (0..10).random()
    println("Угадайте число от 0 до 10")
    while (true) {
        val b = readln().trim().toInt()
        when {
            b > a -> println("Много")
            b < a -> println("Мало")
            else -> {
                println("Угадал")
                break
            }
        }
    }
}
