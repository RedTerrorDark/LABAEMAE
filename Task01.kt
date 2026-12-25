fun main() {
    print("Введите целое положительное число: ")
    val s = readln().trim()
    val sum = s.first().digitToInt() + s.last().digitToInt()
    println("Сумма первой и последней цифры: $sum")
}
