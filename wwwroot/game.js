const connection = new signalR.HubConnectionBuilder()
    .withUrl('/gameHub')
    .withAutomaticReconnect()
    .build();

let playerId = 0;
let joined = false;
let ready = false;
let gameStarting = false;
let gameStartingSeconds = null;
let localPlayerDied = false;
let localSurvivalTimeSeconds = null;
let gameHasEnded = false;

function formatSurvivalTime(seconds) {
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = seconds % 60;
    return `${minutes}:${String(remainingSeconds).padStart(2, "0")}`;
}

function renderPreviousGameStats(players) {
    const container = document.getElementById("lastGameStats");
    const rankedPlayers = [...players]
        .filter(player => player.previousSurvivalTimeSeconds > 0)
        .sort((a, b) => b.previousSurvivalTimeSeconds - a.previousSurvivalTimeSeconds);

    container.innerHTML = "";
    if (rankedPlayers.length === 0) {
        container.classList.add("empty-state");
        container.textContent = "No completed game stats yet.";
        return;
    }

    container.classList.remove("empty-state");
    rankedPlayers.forEach((player, index) => {
        const row = document.createElement("div");
        row.className = "player";
        row.textContent = `${index + 1}. ${player.name} — ${formatSurvivalTime(player.previousSurvivalTimeSeconds)}`;
        container.appendChild(row);
    });
}

function showGameStartingStatus() {
    const message = gameStartingSeconds === null
        ? "All players are ready. Game is starting..."
        : `All players are ready. Game starting in ${gameStartingSeconds}...`;
    document.getElementById("status").innerText = message;
}
function getSessionToken() {
    let token = sessionStorage.getItem("survivalArenaSessionToken");
    if (!token) {
        token = crypto.randomUUID();
        sessionStorage.setItem("survivalArenaSessionToken", token);
    }
    return token;
}

function showJoinedLobby(name, resumed = false) {
    document.getElementById("nameInput").value = name;
    document.getElementById("nameInput").disabled = true;
    document.getElementById("joinButton").disabled = true;
    document.getElementById("readyButton").disabled = false;
    document.getElementById("readyButton").textContent = "Ready";
    document.getElementById("shopButton").disabled = false;
    document.getElementById("mapChoice").disabled = false;
    document.getElementById("gameModeChoice").disabled = false;
    document.getElementById("status").innerText = resumed
        ? "Returned to lobby. Press Ready when you are ready."
        : "Joined lobby. Press Ready.";
}

connection.start()
    .then(async () => {

        console.log("Connected");

        document.getElementById("status").innerText =
            "Connected. Enter your name.";

        const savedName = sessionStorage.getItem("survivalArenaPlayerName");
        if (savedName) {
            const id = await connection.invoke("Join", getSessionToken());
            if (!id) {
                document.getElementById("status").innerText =
                    "Game is starting or in progress. You can join after it ends.";
                return;
            }
            playerId = id;
            joined = true;
            await connection.invoke("SetName", savedName);
            await loadMapChoice();
            await loadGameModeChoice();
            showJoinedLobby(savedName, true);
        }

    })
    .catch(console.error);

document.getElementById("joinButton").addEventListener("click", () => {

    const name =
        document.getElementById("nameInput").value.trim();

    if (name === "") {
        alert("Enter your name.");
        return;
    }

    const token = getSessionToken();
    sessionStorage.setItem("survivalArenaPlayerName", name);

    connection.invoke("Join", token)
        .then(async id => {
            if (!id) {
                document.getElementById("status").innerText =
                    "The lobby is locked because the game is starting. You can join after it ends.";
                return;
            }

            playerId = id;
            joined = true;

            await connection.invoke("SetName", name);
            await loadMapChoice();
            await loadGameModeChoice();
            showJoinedLobby(name);
        })
        .catch(console.error);
});

async function loadMapChoice() {
    const mapChoice = await connection.invoke("GetMapChoice");
    document.getElementById("mapChoice").value = mapChoice;
}

async function loadGameModeChoice() {
    const gameMode = await connection.invoke("GetGameModeChoice");
    document.getElementById("gameModeChoice").value = gameMode;
}

connection.on("LobbyPlayers", players => {

    const container =
        document.getElementById("players");

    container.innerHTML = "";

    players.forEach(player => {

        const div = document.createElement("div");

        div.className = "player";

        div.innerText =
            player.name +
            (player.ready ? " - READY" : " - NOT READY") +
            ` - ${player.coins} coins`;

        container.appendChild(div);

    });

    renderPreviousGameStats(players);

});

connection.on("MapChoiceChanged", mapChoice => {
    document.getElementById("mapChoice").value = mapChoice;
});

connection.on("GameModeChoiceChanged", gameMode => {
    document.getElementById("gameModeChoice").value = gameMode;
});

document.getElementById("mapChoice").addEventListener("change", event => {
    if (!joined) return;

    connection.invoke("SetMapChoice", event.target.value)
        .then(async accepted => {
            if (!accepted)
                await loadMapChoice();
        })
        .catch(async error => {
            console.error(error);
            await loadMapChoice();
        });
});

document.getElementById("gameModeChoice").addEventListener("change", event => {
    if (!joined) return;

    connection.invoke("SetGameModeChoice", event.target.value)
        .then(async accepted => {
            if (!accepted)
                await loadGameModeChoice();
        })
        .catch(async error => {
            console.error(error);
            await loadGameModeChoice();
        });
});

document.getElementById("shopButton").addEventListener("click", async () => {
    if (!joined) return;

    try {
        await connection.invoke("SetReady", false);
        ready = false;
        document.getElementById("readyButton").disabled = false;
        document.getElementById("readyButton").textContent = "Ready";
        document.getElementById("status").innerText = "Unready. You can ready up again from the lobby.";
        window.location.assign("/shop.html");
    } catch (error) {
        console.error(error);
    }
});
document.getElementById("readyButton").addEventListener("click", () => {

    if (!joined)
        return;

    const newReadyState = !ready;

    connection.invoke("SetReady", newReadyState)
        .then(accepted => {
            if (!accepted)
                return;

            ready = newReadyState;
            document.getElementById("readyButton").textContent = ready ? "Unready" : "Ready";
            if (ready && gameStarting) {
                showGameStartingStatus();
            } else {
                document.getElementById("status").innerText = ready
                    ? "Ready. Waiting for other players..."
                    : "Not ready. Waiting for players to get ready.";
            }

        })
        .catch(console.error);
});

connection.on("GameStarted", () => {

    console.log("Game started!");

    if (!joined) {
        document.getElementById("status").innerText =
            "A game has started. You can join after it ends.";
        return;
    }

    gameStarting = false;
    gameStartingSeconds = null;
    localPlayerDied = false;
    localSurvivalTimeSeconds = null;
    gameHasEnded = false;
    document.getElementById("scoreboardOkButton").hidden = true;
    document.getElementById("lobby").style.display = "none";
    document.getElementById("game").style.display = "block";
});

connection.on("GameStarting", () => {
    if (!joined) {
        document.getElementById("status").innerText =
            "A game is starting. You can join after it ends.";
        return;
    }

    gameStarting = true;
    gameStartingSeconds = 5;
    showGameStartingStatus();
});

connection.on("GameStartingCountdown", secondsRemaining => {
    if (!joined)
        return;

    gameStarting = true;
    gameStartingSeconds = secondsRemaining;
    showGameStartingStatus();
});

connection.on("GameStartCancelled", () => {
    gameStarting = false;
    gameStartingSeconds = null;
    document.getElementById("status").innerText = "Waiting for all players to ready up.";
});

connection.on("GameTimerUpdated", elapsed => {
    document.getElementById("gameTimer").innerText = elapsed;
});

connection.on("PlayerDied", (deadPlayerId, survivalTimeSeconds) => {
    if (deadPlayerId === playerId) {
        localPlayerDied = true;
        localSurvivalTimeSeconds = survivalTimeSeconds;
        document.getElementById("scoreboardOkButton").hidden = false;
    }
});

document.getElementById("scoreboardOkButton").addEventListener("click", () => {
    document.getElementById("scoreboardOkButton").hidden = true;
    document.getElementById("game").style.display = "none";
    document.getElementById("lobby").style.display = "block";
    document.getElementById("readyButton").disabled = !gameHasEnded;
    document.getElementById("shopButton").disabled = !gameHasEnded;
    document.getElementById("mapChoice").disabled = !gameHasEnded;
    document.getElementById("gameModeChoice").disabled = !gameHasEnded;
    document.getElementById("status").innerText = gameHasEnded
        ? "Game ended. Press Ready to play again."
        : "Scoreboard closed. Waiting for the game to end.";
});

connection.on("GameEnded", () => {
    gameHasEnded = true;
    ready = false;
    gameStarting = false;
    gameStartingSeconds = null;
    localPlayerDied = false;
    localSurvivalTimeSeconds = null;
    document.getElementById("game").style.display = "none";
    document.getElementById("lobby").style.display = "block";
    document.getElementById("scoreboardOkButton").hidden = true;
    document.getElementById("gameTimer").innerText = "00:00";
    document.getElementById("readyButton").disabled = false;
    document.getElementById("shopButton").disabled = false;
    document.getElementById("mapChoice").disabled = false;
    document.getElementById("gameModeChoice").disabled = false;
    document.getElementById("readyButton").textContent = "Ready";
    document.getElementById("status").innerText = "Everyone was eliminated. Press Ready to play again.";
});

const keys = {};

window.addEventListener("keydown", e => {

    if (
        ['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown']
            .includes(e.key)
    ) {

        keys[e.key] = true;

        sendInput();

        e.preventDefault();
    }
});


window.addEventListener("keyup", e => {

    if (
        ['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown']
            .includes(e.key)
    ) {

        keys[e.key] = false;

        sendInput();

        e.preventDefault();
    }
});


function sendInput() {

    if (!joined || !ready)
        return;

    let vx = 0;
    let vy = 0;

    if (keys['ArrowLeft'])
        vx -= 1;

    if (keys['ArrowRight'])
        vx += 1;

    if (keys['ArrowUp'])
        vy -= 1;

    if (keys['ArrowDown'])
        vy += 1;

    connection.invoke(
        'SendInput',
        vx,
        vy
    ).catch(console.error);
}

// ---------- Rendering ----------

const canvas = document.getElementById("gameFrame");
const ctx = canvas.getContext("2d");

// The server sends about 30 frames per second, the browser draws 60.
// We keep the last two frames and move players smoothly between them.
let previousFrame = null;
let currentFrame = null;
let previousFrameTime = 0;
let currentFrameTime = 0;

// Used only when the server runs SystemDrawingRenderer (PNG frames)
let pngFrame = null;

connection.on("Frame", base64 => {

    if (base64.startsWith("iVBOR")) {
        const image = new Image();
        image.src = "data:image/png;base64," + base64;
        pngFrame = image;
        return;
    }

    const bytes = Uint8Array.from(atob(base64), c => c.charCodeAt(0));
    const frame = JSON.parse(new TextDecoder().decode(bytes));

    previousFrame = currentFrame;
    previousFrameTime = currentFrameTime;
    currentFrame = frame;
    currentFrameTime = performance.now();
    const localPlayer = frame.players.find(player => player.id === playerId);
    if (localPlayer)
        document.getElementById("healthValue").innerText = localPlayer.health;
    pngFrame = null;
});

function abilityColor(name) {
    switch (name) {
        case "Speed Boost": return "gold";
        case "Shield": return "deepskyblue";
        case "Ghost": return "gray";
        default: return "black";
    }
}

// Position between the previous and the current server frame
function smoothPosition(player) {

    if (!previousFrame)
        return player;

    const old = previousFrame.players.find(p => p.id === player.id);

    if (!old)
        return player;

    const interval = currentFrameTime - previousFrameTime;
    const t = Math.min((performance.now() - currentFrameTime) / interval, 1);

    return {
        x: old.x + (player.x - old.x) * t,
        y: old.y + (player.y - old.y) * t
    };
}

function drawFrame() {

    requestAnimationFrame(drawFrame);

    if (document.getElementById("game").style.display !== "block")
        return;

    if (pngFrame) {
        ctx.drawImage(pngFrame, 0, 0, canvas.width, canvas.height);
        drawDeathOverlay();
        return;
    }

    if (!currentFrame)
        return;

    // Area outside the map
    ctx.fillStyle = "#333";
    ctx.fillRect(0, 0, canvas.width, canvas.height);

    // Camera: the canvas shows only the part of the map around our player
    const camera = cameraPosition();
    ctx.save();
    ctx.translate(-camera.x, -camera.y);

    ctx.fillStyle = "white";
    ctx.fillRect(0, 0, currentFrame.width, currentFrame.height);
    drawGrid();
    ctx.font = "bold 13px Arial";

    currentFrame.walls.forEach(wall => {
        ctx.save();
        ctx.fillStyle = wall.color || "dimgray";

        if (wall.glowIntensity > 0) {
            ctx.shadowColor = wall.color;
            ctx.shadowBlur = 15 * wall.glowIntensity;
        }

        if (wall.isRound) {
            ctx.beginPath();
            ctx.ellipse(wall.x + wall.width / 2, wall.y + wall.height / 2,
                wall.width / 2, wall.height / 2, 0, 0, Math.PI * 2);
            ctx.fill();
        } else {
            ctx.fillRect(wall.x, wall.y, wall.width, wall.height);
        }

        ctx.restore();
    });

    currentFrame.enemies?.forEach(enemy => {
        ctx.fillStyle = enemy.color || "red";
        if (enemy.type === "Lazer" || enemy.type === "SpaceLazer") {
            ctx.strokeStyle = enemy.color || "red";
            ctx.lineWidth = enemy.width;
            ctx.beginPath();
            ctx.moveTo(enemy.x + enemy.width / 2, enemy.y);
            ctx.lineTo(enemy.x + enemy.width / 2, enemy.y + enemy.height);
            ctx.stroke();
        } else if (enemy.type === "Bomb" || enemy.type === "SpaceBomb") {
            ctx.beginPath();
            ctx.arc(enemy.x + enemy.width / 2, enemy.y + enemy.height / 2,
                Math.min(enemy.width, enemy.height) / 2, 0, Math.PI * 2);
            ctx.fill();
            if (enemy.timeRemaining != null) {
                const timer = `${Math.max(0, enemy.timeRemaining).toFixed(1)}s`;
                const centerX = enemy.x + enemy.width / 2;
                ctx.textAlign = "center";
                ctx.lineWidth = 3;
                ctx.strokeStyle = "white";
                ctx.strokeText(timer, centerX, enemy.y - 6);
                ctx.fillStyle = "black";
                ctx.fillText(timer, centerX, enemy.y - 6);
                ctx.textAlign = "left";
            }
        } else {
            ctx.beginPath();
            ctx.moveTo(enemy.x + enemy.width / 2, enemy.y);
            ctx.lineTo(enemy.x + enemy.width, enemy.y + enemy.height);
            ctx.lineTo(enemy.x, enemy.y + enemy.height);
            ctx.closePath();
            ctx.fill();
        }
        drawEnemyEffect(enemy);
    });

    function drawEnemyEffect(enemy) {
        const time = enemy.effectTime || 0;
        const count = enemy.particleCount || 0;
        const color = enemy.particleColor || "white";
        ctx.save();
        ctx.fillStyle = color;
        ctx.strokeStyle = color;
        ctx.globalAlpha = 0.75;

        if (enemy.effectType === "thruster") {
            // Exhaust trails behind the rocket's current horizontal direction.
            const direction = enemy.horizontalDirection < 0 ? 1 : -1;
            for (let i = 0; i < count; i++) {
                const phase = (time * 9 + i / count) % 1;
                const x = enemy.x + enemy.width / 2 + direction * (enemy.width * 0.45 + phase * 14);
                const y = enemy.y + enemy.height * (0.32 + ((i * 37) % 60) / 100);
                ctx.globalAlpha = 1 - phase;
                ctx.beginPath();
                ctx.arc(x, y, 2 + (1 - phase) * 2, 0, Math.PI * 2);
                ctx.fill();
            }
        } else if (enemy.effectType === "sparkles") {
            for (let i = 0; i < count; i++) {
                const phase = (time * 2.5 + i / count) % 1;
                const x = enemy.x + enemy.width / 2 + Math.sin(time * 8 + i * 2.4) * (enemy.width * 0.8 + 4);
                const y = enemy.y + ((time * 35 + i * enemy.height / count) % enemy.height);
                ctx.globalAlpha = 1 - phase;
                ctx.beginPath();
                ctx.moveTo(x - 3, y);
                ctx.lineTo(x + 3, y);
                ctx.moveTo(x, y - 3);
                ctx.lineTo(x, y + 3);
                ctx.stroke();
            }
        } else if (enemy.effectType === "explosion") {
            // Sparks pulse outward from the bomb, staying visible beyond its body.
            const centerX = enemy.x + enemy.width / 2;
            const centerY = enemy.y + enemy.height / 2;
            for (let i = 0; i < count; i++) {
                const phase = (time * 1.8 + i / count) % 1;
                const angle = i * Math.PI * 2 / count + time * 0.7;
                const radius = Math.min(enemy.width, enemy.height) * 0.52 + phase * 12;
                ctx.globalAlpha = 1 - phase;
                ctx.beginPath();
                ctx.arc(centerX + Math.cos(angle) * radius, centerY + Math.sin(angle) * radius,
                    2 + (1 - phase) * 1.5, 0, Math.PI * 2);
                ctx.fill();
            }
        }
        ctx.restore();
    }

    currentFrame.abilities.forEach(ability => {
        ctx.fillStyle = abilityColor(ability.name);
        ctx.beginPath();
        ctx.arc(ability.x + 15, ability.y + 15, 15, 0, Math.PI * 2);
        ctx.fill();
        ctx.fillStyle = "black";
        ctx.fillText(ability.name[0], ability.x + 10, ability.y + 20);
    });

    currentFrame.players.forEach(player => {
        if (player.health <= 0)
            return;

        const position = smoothPosition(player);

        drawSkin(ctx, player, position.x, position.y, 50);

        if (player.ability) {
            ctx.strokeStyle = abilityColor(player.ability);
            ctx.lineWidth = 4;
            ctx.strokeRect(position.x - 2, position.y - 2, 54, 54);
            ctx.fillStyle = "black";
            ctx.fillText(player.ability, position.x, position.y - 8);
        }
    });

    ctx.restore();
    drawDeathOverlay();
}

function drawDeathOverlay() {
    const me = currentFrame && currentFrame.players.find(player => player.id === playerId);
    if (!localPlayerDied && (!me || me.health > 0))
        return;

    const bannerWidth = Math.min(canvas.width - 40, 440);
    const bannerHeight = 180;
    const left = (canvas.width - bannerWidth) / 2;
    const top = (canvas.height - bannerHeight) / 2;

    ctx.fillStyle = "rgba(0, 0, 0, 0.78)";
    ctx.fillRect(left, top, bannerWidth, bannerHeight);
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    ctx.fillStyle = "#ff4b4b";
    ctx.font = "bold 36px Arial";
    ctx.fillText("YOU DIED", canvas.width / 2, top + 30);
    ctx.fillStyle = "white";
    ctx.font = "16px Arial";
    ctx.fillText("Waiting for the other players...", canvas.width / 2, top + 72);
    if (localSurvivalTimeSeconds !== null) {
        ctx.font = "18px Arial";
        ctx.fillText(`Time survived: ${formatSurvivalTime(localSurvivalTimeSeconds)}`,
            canvas.width / 2, top + 112);
    }
    ctx.textAlign = "left";
    ctx.textBaseline = "alphabetic";
}

// Top-left corner of the visible area, centered on our player
function cameraPosition() {

    const me = currentFrame.players.find(p => p.id === playerId);

    if (!me)
        return { x: 0, y: 0 };

    const position = smoothPosition(me);
    const x = position.x + 25 - canvas.width / 2;
    const y = position.y + 25 - canvas.height / 2;

    return {
        x: Math.max(0, Math.min(x, currentFrame.width - canvas.width)),
        y: Math.max(0, Math.min(y, currentFrame.height - canvas.height))
    };
}

// Light grid so movement is visible even when no walls are on screen
function drawGrid() {

    ctx.strokeStyle = "#eee";
    ctx.lineWidth = 1;
    ctx.beginPath();

    for (let x = 0; x <= currentFrame.width; x += 100) {
        ctx.moveTo(x, 0);
        ctx.lineTo(x, currentFrame.height);
    }

    for (let y = 0; y <= currentFrame.height; y += 100) {
        ctx.moveTo(0, y);
        ctx.lineTo(currentFrame.width, y);
    }

    ctx.stroke();
}

requestAnimationFrame(drawFrame);

