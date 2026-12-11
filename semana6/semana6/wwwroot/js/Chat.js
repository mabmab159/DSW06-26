var cn = new signalR.HubConnectionBuilder().withUrl("/chat").build();

cn.on("ReceiveMessage", function (user, message) {
    let fecha = new Date().toLocaleTimeString();
    let mensaje = "<div>[" + fecha + "] <strong>" + user + "</strong>: " + message + "</div>";
    document.getElementById("listaMensajes").innerHTML += mensaje;
});

cn.start().then(function () {
    document.getElementById("listaMensajes").innerHTML = "";
}).catch(function (err) {
    return console.error(err.toString());
})

document.getElementById("btnEnviar").addEventListener("click", function (event) {
    let usuario = document.getElementById("txtUsuario").value;
    let mensaje = document.getElementById("txtMensaje").value;
    cn.invoke("SendMessage", usuario, mensaje).catch(function (err) {
        return console.error(err.toString());
    });
    event.preventDefault();
});
