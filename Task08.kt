class NumberArray(private val numbers: DoubleArray) {
    fun positiveSum(): Double = numbers.filter { it > 0 }.sum()

    fun product(): Double = numbers.fold(1.0) { acc, x -> acc * x }

    fun mean(): Double = numbers.average()
}

fun main() {
    val arr = NumberArray(doubleArrayOf(3.0, -2.0, 5.0, 4.0, -1.0))
    println("Сумма положительных: ${arr.positiveSum()}")
    println("Произведение: ${arr.product()}")
    println("Среднее арифметическое: ${arr.mean()}")
}
