fun main() {
    val a = intArrayOf(1, 5, 2, 8, 3, 3, 9, 4, 10)

    print("for: ")
    for (i in 1 until a.size - 1) {
        if (a[i] > a[i - 1] && a[i] > a[i + 1]) print("${a[i]} ")
    }
    println()

    print("while: ")
    var i = 1
    while (i < a.size - 1) {
        if (a[i] > a[i - 1] && a[i] > a[i + 1]) print("${a[i]} ")
        i++
    }
    println()

    print("forEach: ")
    a.indices.forEach { j ->
        if (j > 0 && j < a.lastIndex && a[j] > a[j - 1] && a[j] > a[j + 1]) print("${a[j]} ")
    }
    println()
}
