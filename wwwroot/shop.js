const connection = new signalR.HubConnectionBuilder()
    .withUrl('/gameHub')
    .withAutomaticReconnect()
    .build();

function getSessionToken() {
    let token = sessionStorage.getItem("survivalArenaSessionToken");
    if (!token) {
        token = crypto.randomUUID();
        sessionStorage.setItem("survivalArenaSessionToken", token);
    }
    return token;
}

function showStatus(status, message = "") {
    document.getElementById("shopCoins").innerText = "Coins: " + status.coins;
    document.getElementById("shopMessage").innerText = message;
    document.getElementById("undoButton").disabled = !status.canUndo;
    const items = document.getElementById("shopItems");
    items.replaceChildren();

    status.skins.forEach(skin => {
        const row = document.createElement("div");
        row.className = "shop-item";

        const label = document.createElement("span");
        label.innerText = skin.name + " - " + skin.price + " coins";

        const preview = document.createElement("canvas");
        preview.className = "skin-preview";
        preview.setAttribute("role", "img");
        preview.setAttribute("aria-label", skin.name + " skin preview");
        preview.width = 36;
        preview.height = 36;
        drawSkin(preview.getContext("2d"), skin, 0, 0, 36);

        const equipButton = document.createElement("button");
        equipButton.innerText = skin.equipped ? "Equipped" : "Equip";
        equipButton.disabled = skin.equipped || !skin.purchased;
        equipButton.addEventListener("click", async () => {
            const updated = await connection.invoke("EquipSkin", skin.name);
            showStatus(updated, "Equipped " + skin.name + ".");
        });

        const buyButton = document.createElement("button");
        buyButton.innerText = skin.purchased ? "Owned" : "Buy (" + skin.price + ")";
        buyButton.disabled = skin.purchased;
        buyButton.addEventListener("click", async () => {
            const updated = await connection.invoke("BuySkin", skin.name);
            showStatus(updated, updated.coins < status.coins
                ? "Bought " + skin.name + "."
                : "Not enough coins to buy this color.");
        });

        row.append(preview, label, equipButton, buyButton);
        items.appendChild(row);
    });
}

connection.start()
    .then(async () => {
        const playerId = await connection.invoke("Join", getSessionToken());
        if (!playerId)
            throw new Error("Could not reconnect to the lobby.");
        const status = await connection.invoke("GetShopStatus");
        showStatus(status);
    })
    .catch(error => {
        console.error(error);
        document.getElementById("shopMessage").innerText =
            "Could not connect to the lobby: " + (error?.message || "unknown error");
    });

document.getElementById("backButton").innerText = "Back to lobby";
document.getElementById("undoButton").addEventListener("click", async () => {
    const undone = await connection.invoke("UndoShopAction");
    const status = await connection.invoke("GetShopStatus");
    showStatus(status, undone ? "Last shop action undone." : "There is no shop action to undo.");
});
document.getElementById("backButton").addEventListener("click", () => {
    window.location.assign("/index.html");
});
