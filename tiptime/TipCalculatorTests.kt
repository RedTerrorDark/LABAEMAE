package com.example.tiptime

import org.junit.Assert.assertEquals
import org.junit.Test
import java.text.NumberFormat

class TipCalculatorTests {

    @Test
    fun calculateTip_20PercentNoRoundup() {
        val amount = 10.00
        val tipPercent = 20.00
        val expectedTip = NumberFormat.getCurrencyInstance().format(2)
        val actualTip = calculateTip(amount = amount, tipPercent = tipPercent, roundUp = false)
        assertEquals(expectedTip, actualTip)
    }

    @Test
    fun calculateTip_20PercentWithRoundup() {
        val amount = 10.00
        val tipPercent = 20.00
        val expectedTip = NumberFormat.getCurrencyInstance().format(2) // ceil(2) = 2
        val actualTip = calculateTip(amount = amount, tipPercent = tipPercent, roundUp = true)
        assertEquals(expectedTip, actualTip)
    }

    @Test
    fun calculateTip_15PercentWithRoundup() {
        val amount = 10.00
        val tipPercent = 15.00
        // 10 * 0.15 = 1.5, ceil(1.5) = 2.0
        val expectedTip = NumberFormat.getCurrencyInstance().format(2.0)
        val actualTip = calculateTip(amount = amount, tipPercent = tipPercent, roundUp = true)
        assertEquals(expectedTip, actualTip)
    }
}