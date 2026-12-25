fun isPrime(x: Int): Boolean {
    if (x < 2) return false
    var d = 2
    while (d * d <= x) {
        if (x % d == 0) return false
        d++
    }
    return true
}

fun main() {
    print("Введите n: ")
    val n = readln().trim().toInt()
    var found = 0
    var x = 2
    while (found < n) {
        if (isPrime(x)) {
            found++
            val suffix = if (found % 10 == 3 && found % 100 != 13) "е" else "ое"
            println("$found-$suffix число: $x")
        }
        x++
    }
}
