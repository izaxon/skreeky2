if (navigator.appName == 'Netscape')
    var language = navigator.language;
else
    var language = navigator.browserLanguage;

var code = language.substring(0, 2);

var peers = 0;
var users = 0;
var msg = 0;

//document.write("<P>Language = " + code);

setTimeout("run()", 5000);

var lastUrl = "";
function run() {
    soundManagerInit();
    socket_connect('skreeky.com', 443);
    socket_send("HELO: Javascript,2\n");
    infoTimer();
    //document.getElementById('button_run').style.display = "none";   // hide connect button
    //document.getElementById('button_run').innerHTML = "Reconnect";
    //document.getElementById('result').innerHTML = "";
}

function infoTimer() {
    t = setTimeout("infoTimer()", 10000);
    sendInfo();
}

function sendInfo() {
    //var channelName = document.getElementById('Channel').options[document.getElementById('Channel').selectedIndex].text;
    var channelName = "ALL-" + code;
    socket_send("INFO: 57,12,24000000,MP3," + channelName + ",1\n");
}

function debug(text) {
    //document.getElementById('result').innerHTML += text + "</BR>\n";
}

function play(url) {
    document.getElementById('VIDEO').URL = url;
    lastUrl = url;
}

function replay() {
    play(lastUrl);
}

function tooltip(text) {
    try
    {
        document.getElementById('logo').setAttribute("title", text);
    }
    catch(E)
    {
    }
}

function on_socket_get(message) {
    if (typeof on_socket_get.counter == 'undefined') {
        on_socket_get.counter = 0;
    }
    index = message.indexOf(":", 0);
    if (index != -1) {
        cmd = message.substr(0, index);
        param = message.toString().substr(index + 2);
        args = param.split(",");
        //document.getElementById('result').innerHTML += cmd + " - " + param + "</BR>\n";
        //document.getElementById('logo').setAttribute("title", cmd + " - " + param);
        switch (cmd) {
            case "HELO":
                //args = param.split(",");
                server = args[0];
                port = args[1];
                serviceUrl = args[2];
                break;
            case "STAT":
                //debug(cmd);
                //debug(param);
                //args = param.split(",");
                users = args[0];
                peers = args[1];
                channel = args[2];
                range = args[3];
                canSend = args[4];
                //debug("Peers = " + peers);
                //debug("Users = " + users);
                try
                {
                    document.getElementById('users_count').innerHTML = users.toString();
                }
                catch(E)
                {
                }
                try
                {
                    document.getElementById('peers_count').innerHTML = peers;
                }
                catch(E)
                {
                }
                break;
            case "GOT":
                url = args[0];
                //debug("PLAY " + url);
                //soundManager.play(url);
                //soundManager.play('page');
                //soundManager.addMovie('movie', url);
                //soundManager.play('movie');
                play(url);
                on_socket_get.counter++;
                try
                {
                    document.getElementById('msg_count').innerHTML = on_socket_get.counter.toString();
                }
                catch(E)
                {
                }
                break;
        }
        tooltip("Users: " + users.toString() + "  Peers: " + peers.toString() + "  Messages: " + on_socket_get.counter.toString());
    }
    else {
        //document.getElementById('result').innerHTML += message;
        //document.getElementById('result').innerHTML += "</BR>\n";
    }
}
