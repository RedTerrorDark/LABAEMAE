fun main() {
    val a = intArrayOf(4, 7, 2, 9, 3, 5)

    var p = 1L
    var mn = a[0]
    var mx = a[0]
    for (x in a) {
        p *= x
        if (x < mn) mn = x
        if (x > mx) mx = x
    }
    println("for: произведение=$p, min=$mn, max=$mx")

    p = 1L
    mn = a[0]
    mx = a[0]
    var i = 0
    while (i < a.size) {
        p *= a[i]
        if (a[i] < mn) mn = a[i]
        if (a[i] > mx) mx = a[i]
        i++
    }
    println("while: произведение=$p, min=$mn, max=$mx")

    p = 1L
    mn = a[0]
    mx = a[0]
    a.forEach {
        p *= it
        if (it < mn) mn = it
        if (it > mx) mx = it
    }
    println("forEach: произведение=$p, min=$mn, max=$mx")

    val product = a.map { it.toLong() }.reduce { acc, x -> acc * x }
    val minR = a.reduce { acc, x -> if (x < acc) x else acc }
    val maxR = a.reduce { acc, x -> if (x > acc) x else acc }
    println("reduce: произведение=$product, min=$minR, max=$maxR")

    println("min()/max(): min=${a.min()}, max=${a.max()}")
}
