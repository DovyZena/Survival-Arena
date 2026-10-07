const connection = new signalR.HubConnectionBuilder()
    .withUrl('/gameHub')
    .withAutomaticReconnect()
    .build();

let playerId = 0;
let joined = false;
let ready = false;


// -------------------------
// Connection
// -------------------------

connection.start()
    .then(() => {

        console.log("Connected");

        document.getElementById("status").innerText =
            "Connected. Enter your name.";

    })
    .catch(console.error);


// -------------------------
// Join lobby
// -------------------------

document.getElementById("joinButton").addEventListener("click", () => {

    const name =
        document.getElementById("nameInput").value.trim();

    if (name === "") {
        alert("Enter your name.");
        return;
    }

    connection.invoke("Join")
        .then(id => {

            playerId = id;
            joined = true;

            console.log("Joined as player", id);

            return connection.invoke("SetName", name);
        })
        .then(() => {

            document.getElementById("nameInput").disabled = true;
            document.getElementById("joinButton").disabled = true;
            document.getElementById("readyButton").disabled = false;

            document.getElementById("status").innerText =
                "Joined lobby. Press Ready.";

        })
        .catch(console.error);
});


// -------------------------
// Lobby players
// -------------------------

connection.on("LobbyPlayers", players => {

    const container =
        document.getElementById("players");

    container.innerHTML = "";

    players.forEach(player => {

        const div = document.createElement("div");

        div.className = "player";

        div.innerText =
            player.name +
            (player.ready ? " - READY" : " - NOT READY");

        container.appendChild(div);

    });
});


// -------------------------
// Ready
// -------------------------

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


// -------------------------
// Game started
// -------------------------

connection.on("GameStarted", () => {

    console.log("Game started!");

    document.getElementById("lobby").style.display = "none";
    document.getElementById("game").style.display = "block";

    refreshFrame();
});


// -------------------------
// Movement
// -------------------------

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


// -------------------------
// Game frame
// -------------------------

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