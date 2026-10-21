const connection = new signalR.HubConnectionBuilder()
    .withUrl('/gameHub')
    .withAutomaticReconnect()
    .build();

let playerId = 0;
let joined = false;
let ready = false;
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
    document.getElementById("shopButton").disabled = false;
    document.getElementById("mapChoice").disabled = false;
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
            if (!id) throw new Error("Could not rejoin the lobby.");
            playerId = id;
            joined = true;
            await connection.invoke("SetName", savedName);
            await loadMapChoice();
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
            if (!id) throw new Error("Could not join the lobby.");

            playerId = id;
            joined = true;

            await connection.invoke("SetName", name);
            await loadMapChoice();
            showJoinedLobby(name);
        })
        .catch(console.error);
});

async function loadMapChoice() {
    const mapChoice = await connection.invoke("GetMapChoice");
    document.getElementById("mapChoice").value = mapChoice;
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

});

connection.on("MapChoiceChanged", mapChoice => {
    document.getElementById("mapChoice").value = mapChoice;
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

document.getElementById("shopButton").addEventListener("click", async () => {
    if (!joined) return;

    try {
        await connection.invoke("SetReady", false);
        ready = false;
        document.getElementById("readyButton").disabled = false;
        document.getElementById("status").innerText = "Unready. You can ready up again from the lobby.";
        window.location.assign("/shop.html");
    } catch (error) {
        console.error(error);
    }
});
document.getElementById("readyButton").addEventListener("click", () => {

    if (!joined)
        return;

    connection.invoke("SetReady", true)
        .then(() => {

            ready = true;

            document.getElementById("readyButton").disabled = true;

            document.getElementById("status").innerText =
                "Ready. Waiting for other players...";

        })
        .catch(console.error);
});

connection.on("GameStarted", () => {

    console.log("Game started!");

    document.getElementById("lobby").style.display = "none";
    document.getElementById("game").style.display = "block";

    refreshFrame();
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

function refreshFrame() {

    const game =
        document.getElementById('game');

    if (game.style.display === "none")
        return;

    const img =
        document.getElementById('gameFrame');

    img.src = `/frame?ts=${Date.now()}`;
}


setInterval(refreshFrame, 100);

