const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chatHub")
    .build();

connection.on("ReceiveMessage", (user, message) => {
    document.getElementById("messages").innerHTML += 
        `<div><b>${user}:</b> ${message}</div>`;
});

connection.on("ReceivePrivate", (user, message) => {
    document.getElementById("messages").innerHTML += 
        `<div style="color:red"><b>PRIVATE ${user}:</b> ${message}</div>`;
});

connection.on("ReceiveFile", (user, filename, base64) => {
    const link = document.createElement("a");
    link.href = "data:application/octet-stream;base64," + base64;
    link.download = filename;
    link.textContent = `${user} sent file: ${filename}`;

    const div = document.createElement("div");
    div.appendChild(link);

    document.getElementById("messages").appendChild(div);
});

document.getElementById("send").onclick = function () {
    const msg = document.getElementById("message").value;
    connection.invoke("SendMessage", msg);
};

document.getElementById("sendPrivate").onclick = function () {
    const id = document.getElementById("privateId").value;
    const msg = document.getElementById("privateMsg").value;
    connection.invoke("SendPrivate", id, msg);
};

document.getElementById("sendFile").onclick = function () {
    const file = document.getElementById("file").files[0];
    const reader = new FileReader();
    reader.onload = function () {
        const base64 = reader.result.split(',')[1];
        connection.invoke("SendFile", file.name, base64);
    };
    reader.readAsDataURL(file);
};

connection.start();
