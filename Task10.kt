open class Vehicle {
    open val speed: Int = 0
    open val name: String = "Транспорт"

    open fun start() = println("$name начал движение со скоростью $speed км/ч")

    open fun stop() = println("$name остановился")
}

class Boat : Vehicle() {
    override val speed = 40
    override val name = "Лодка"

    override fun start() = println("$name отплыла со скоростью $speed км/ч")

    override fun stop() = println("$name причалила к берегу")
}

class Plane : Vehicle() {
    override val speed = 800
    override val name = "Самолёт"

    override fun start() = println("$name взлетел и летит со скоростью $speed км/ч")

    override fun stop() = println("$name совершил посадку")
}

class Tank : Vehicle() {
    override val speed = 60
    override val name = "Танк"

    override fun start() = println("$name начал движение со скоростью $speed км/ч")

    override fun stop() = println("$name остановился")
}

fun main() {
    listOf(Boat(), Plane(), Tank()).forEach {
        it.start()
        it.stop()
    }
}
