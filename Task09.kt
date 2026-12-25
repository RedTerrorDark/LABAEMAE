import kotlin.math.sqrt

class Vector(val x: Double, val y: Double, val z: Double) {
    fun length(): Double = sqrt(x * x + y * y + z * z)

    infix fun dot(other: Vector): Double = x * other.x + y * other.y + z * other.z

    operator fun times(other: Vector): Double = dot(other)
}

fun scalarProduct(a: Vector, b: Vector): Double = a.x * b.x + a.y * b.y + a.z * b.z

fun main() {
    val v1 = Vector(1.0, 2.0, 3.0)
    val v2 = Vector(3.0, 2.0, 1.0)
    println("Длина первого вектора: ${v1.length()}")
    println("Метод: ${v1.dot(v2)}")
    println("Инфиксная запись: ${v1 dot v2}")
    println("Оператор *: ${Vector(1.0, 2.0, 3.0) * Vector(3.0, 2.0, 1.0)}")
    println("Внешняя функция: ${scalarProduct(v1, v2)}")
}
