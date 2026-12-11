function drawSkin(ctx, skin, x, y, size) {
    const color = skin.color || skin.previewColor || skin.skinColor || skin.name || skin.skin;
    const shape = skin.shape || skin.previewShape || skin.skinShape || "square";
    const icon = skin.icon || skin.previewIcon || skin.skinIcon || "";
    const inset = size * 0.06;
    const left = x + inset;
    const top = y + inset;
    const bodySize = size - inset * 2;

    ctx.save();
    ctx.fillStyle = color;
    ctx.beginPath();
    if (shape === "circle") {
        ctx.arc(x + size / 2, y + size / 2, bodySize / 2, 0, Math.PI * 2);
    } else if (shape === "star") {
        traceStar(ctx, x + size / 2, y + size / 2, bodySize * 0.49, bodySize * 0.23);
    } else if (shape === "heart") {
        traceHeart(ctx, x + size / 2, y + size / 2, bodySize * 0.48);
    } else if (shape === "ghost") {
        traceGhost(ctx, left, top, bodySize);
    } else {
        ctx.rect(left, top, bodySize, bodySize);
    }
    ctx.fill();

    if (icon)
        drawSkinIcon(ctx, icon, x, y, size);
    ctx.restore();
}

function traceStar(ctx, cx, cy, outer, inner) {
    for (let i = 0; i < 10; i++) {
        const radius = i % 2 === 0 ? outer : inner;
        const angle = -Math.PI / 2 + i * Math.PI / 5;
        const px = cx + Math.cos(angle) * radius;
        const py = cy + Math.sin(angle) * radius;
        if (i === 0) ctx.moveTo(px, py);
        else ctx.lineTo(px, py);
    }
    ctx.closePath();
}

function traceHeart(ctx, cx, cy, radius) {
    ctx.moveTo(cx, cy + radius * 0.85);
    ctx.bezierCurveTo(cx - radius * 1.3, cy + radius * 0.05, cx - radius * 0.85, cy - radius * 0.95, cx, cy - radius * 0.35);
    ctx.bezierCurveTo(cx + radius * 0.85, cy - radius * 0.95, cx + radius * 1.3, cy + radius * 0.05, cx, cy + radius * 0.85);
    ctx.closePath();
}

function traceGhost(ctx, x, y, size) {
    ctx.moveTo(x + size * 0.15, y + size * 0.9);
    ctx.lineTo(x + size * 0.15, y + size * 0.42);
    ctx.arc(x + size / 2, y + size * 0.42, size * 0.35, Math.PI, 0);
    ctx.lineTo(x + size * 0.85, y + size * 0.9);
    ctx.lineTo(x + size * 0.68, y + size * 0.8);
    ctx.lineTo(x + size * 0.5, y + size * 0.9);
    ctx.lineTo(x + size * 0.32, y + size * 0.8);
    ctx.closePath();
}

function drawSkinIcon(ctx, icon, x, y, size) {
    const cx = x + size / 2;
    const cy = y + size / 2;
    const unit = size / 50;
    ctx.strokeStyle = "#20242b";
    ctx.fillStyle = "#20242b";
    ctx.lineWidth = Math.max(1.5, size * 0.055);
    ctx.lineCap = "round";
    ctx.lineJoin = "round";

    if (icon === "crown") {
        ctx.beginPath();
        ctx.moveTo(cx - 16 * unit, cy + 10 * unit);
        ctx.lineTo(cx - 19 * unit, cy - 10 * unit);
        ctx.lineTo(cx - 7 * unit, cy - 2 * unit);
        ctx.lineTo(cx, cy - 14 * unit);
        ctx.lineTo(cx + 7 * unit, cy - 2 * unit);
        ctx.lineTo(cx + 19 * unit, cy - 10 * unit);
        ctx.lineTo(cx + 16 * unit, cy + 10 * unit);
        ctx.closePath();
        ctx.fill();
        ctx.fillRect(cx - 16 * unit, cy + 12 * unit, 32 * unit, 4 * unit);
    } else if (icon === "smile" || icon === "sad") {
        ctx.beginPath();
        ctx.arc(cx - 7 * unit, cy - 5 * unit, 1.8 * unit, 0, Math.PI * 2);
        ctx.arc(cx + 7 * unit, cy - 5 * unit, 1.8 * unit, 0, Math.PI * 2);
        ctx.fill();
        ctx.beginPath();
        if (icon === "smile") ctx.arc(cx, cy - 1 * unit, 9 * unit, 0.2, Math.PI - 0.2);
        else ctx.arc(cx, cy + 12 * unit, 9 * unit, Math.PI + 0.2, Math.PI * 2 - 0.2);
        ctx.stroke();
    }
}
