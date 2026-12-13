package com.example.artspace

import android.content.res.Configuration
import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.foundation.Image
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.width
import androidx.compose.material3.Button
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableIntStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalConfiguration
import androidx.compose.ui.res.painterResource
import androidx.compose.ui.res.stringResource
import androidx.compose.ui.text.style.TextAlign
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        setContent {
            MaterialTheme {
                Surface(
                    modifier = Modifier.fillMaxSize(),
                    color = MaterialTheme.colorScheme.background
                ) {
                    ArtSpaceApp()
                }
            }
        }
    }
}

@Composable
fun ArtSpaceApp() {
    var currentIndex by remember { mutableIntStateOf(0) }
    val configuration = LocalConfiguration.current
    val isLandscape = configuration.orientation == Configuration.ORIENTATION_LANDSCAPE

    if (isLandscape) {
        Row(
            modifier = Modifier.fillMaxSize(),
            verticalAlignment = Alignment.CenterVertically,
            horizontalArrangement = Arrangement.SpaceEvenly
        ) {
            ArtImage(
                imageRes = getImageRes(currentIndex),
                modifier = Modifier
                    .weight(1f)
                    .padding(16.dp)
                    .height(400.dp)
            )
            Column(
                modifier = Modifier
                    .weight(1f)
                    .padding(16.dp),
                horizontalAlignment = Alignment.CenterHorizontally,
                verticalArrangement = Arrangement.Center
            ) {
                ArtTitle(titleRes = getTitleRes(currentIndex))
                ArtControls(
                    currentIndex = currentIndex,
                    totalImages = 4,
                    onPrevious = { if (currentIndex > 0) currentIndex-- },
                    onNext = { if (currentIndex < 3) currentIndex++ }
                )
            }
        }
    } else {
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(16.dp),
            horizontalAlignment = Alignment.CenterHorizontally,
            verticalArrangement = Arrangement.Center
        ) {
            ArtImage(
                imageRes = getImageRes(currentIndex),
                modifier = Modifier
                    .fillMaxWidth()
                    .height(400.dp)
            )
            ArtTitle(titleRes = getTitleRes(currentIndex))
            ArtControls(
                currentIndex = currentIndex,
                totalImages = 4,
                onPrevious = { if (currentIndex > 0) currentIndex-- },
                onNext = { if (currentIndex < 3) currentIndex++ }
            )
        }
    }
}

@Composable
fun ArtImage(imageRes: Int, modifier: Modifier = Modifier) {
    Box(
        modifier = modifier,
        contentAlignment = Alignment.Center
    ) {
        Image(
            painter = painterResource(id = imageRes),
            contentDescription = null,
            contentScale = ContentScale.Crop,
            modifier = Modifier.fillMaxSize()
        )
    }
}

@Composable
fun ArtTitle(titleRes: Int) {
    Text(
        text = stringResource(id = titleRes),
        fontSize = 32.sp,
        textAlign = TextAlign.Center,
        modifier = Modifier.padding(16.dp)
    )
}

@Composable
fun ArtControls(
    currentIndex: Int,
    totalImages: Int,
    onPrevious: () -> Unit,
    onNext: () -> Unit
) {
    Row(
        horizontalArrangement = Arrangement.spacedBy(16.dp),
        modifier = Modifier.padding(16.dp)
    ) {
        Button(
            onClick = onPrevious,
            enabled = currentIndex > 0
        ) {
            Text(stringResource(id = R.string.previous))
        }
        Button(
            onClick = onNext,
            enabled = currentIndex < totalImages - 1
        ) {
            Text(stringResource(id = R.string.next))
        }
    }
}

fun getImageRes(index: Int): Int = when (index) {
    0 -> R.drawable.art1
    1 -> R.drawable.art2
    2 -> R.drawable.art3
    3 -> R.drawable.art4
    else -> R.drawable.art1
}

fun getTitleRes(index: Int): Int = when (index) {
    0 -> R.string.art1_title
    1 -> R.string.art2_title
    2 -> R.string.art3_title
    3 -> R.string.art4_title
    else -> R.string.art1_title
}