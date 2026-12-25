fun main() {
    var count = 0
    var sum = 0.0
    println("Вводите числа (0 - конец ввода):")
    while (true) {
        val x = readln().trim().toDouble()
        if (x == 0.0) break
        count++
        sum += x
    }
    println("Количество: $count")
    println("Сумма: $sum")
    if (count > 0) println("Среднее: ${sum / count}")
    else println("Среднее: нет чисел")
}
