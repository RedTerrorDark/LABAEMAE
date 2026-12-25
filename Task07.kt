import kotlin.math.sqrt

fun sqr(n: Double): Double = n * n

fun discriminant(a: Double, b: Double, c: Double): Double = sqr(b) - 4 * a * c

fun rootsNumber(a: Double, b: Double, c: Double): Int {
    val d = discriminant(a, b, c)
    return when {
        d > 0 -> 2
        d == 0.0 -> 1
        else -> 0
    }
}

fun quadraticRoot(a: Double, b: Double, c: Double) {
    val d = discriminant(a, b, c)
    when (rootsNumber(a, b, c)) {
        2 -> println("x1 = ${(-b + sqrt(d)) / (2 * a)}, x2 = ${(-b - sqrt(d)) / (2 * a)}")
        1 -> println("x = ${-b / (2 * a)}")
        else -> println("Действительных корней нет")
    }
}

fun main() {
    print("a = ")
    val a = readln().trim().toDouble()
    print("b = ")
    val b = readln().trim().toDouble()
    print("c = ")
    val c = readln().trim().toDouble()
    if (a == 0.0) println("Уравнение не квадратное (a = 0)")
    else quadraticRoot(a, b, c)
}
