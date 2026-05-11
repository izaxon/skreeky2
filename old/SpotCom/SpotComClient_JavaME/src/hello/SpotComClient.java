package hello;

import javax.microedition.io.ConnectionNotFoundException;
import javax.microedition.io.Connector;
import javax.microedition.io.SocketConnection;
import javax.microedition.lcdui.*;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;

public class SpotComClient implements Runnable, CommandListener {
    private HelloMIDlet parent;

    private Display display;

    private Form f;

    private StringItem si;

    private TextField tf;

    private boolean stop;

    private Command sendCommand = new Command ("Send", Command.ITEM, 1);

    private Command exitCommand = new Command ("Exit", Command.EXIT, 1);

    InputStream is;

    OutputStream os;

    SocketConnection sc;

    Sender sender;

    String server;

    private int port;

    /*public SpotComClient (HelloMIDlet m, int p) {
        parent = m;
        port = p;
        display = Display.getDisplay (parent);
        f = new Form ("Socket Client");
        si = new StringItem ("Status:", " ");
        tf = new TextField ("Send:", "", 30, TextField.ANY);
        f.append (si);
        f.append (tf);
        f.addCommand (exitCommand);
        f.addCommand (sendCommand);
        f.setCommandListener (this);
        display.setCurrent (f);
    }*/

    public SpotComClient (String server, int port)
    {
        this.port = port;
        this.server = new String(server);
    }
    /**
     * Start the client thread
     */
    public void start () {
        Thread t = new Thread (this);
        t.start ();
    }

    public void run () {
        String portString = String.valueOf (port);
        try {
         /*        Alert b = new Alert ( "SpotCom Client", "Connected to server on port " + portString, null, AlertType.ERROR);
                b.setTimeout(1000);
       // TODO:     a.setCommandListener (this);
                display.setCurrent (b);*/

            sc = (SocketConnection) Connector.open (
                "socket://" + server + ":" + portString);
            //si.setText ("Connected to server on port " + portString);
            //System.out.writeln("Connected to server on port " + portString);
            is = sc.openInputStream ();
            os = sc.openOutputStream ();

            // Start the thread for sending messages - see Sender's main
            // comment for explanation
            sender = new Sender (os);

            // Loop forever, receiving data
            while (true) {
//                System.err.println("!!!!!");
//                if(true) throw new Exception("1");
                StringBuffer sb = new StringBuffer ();
                int c;

                while (((c = is.read ()) != '\n') && (c != -1) && (c != '\r')) {
                    sb.append ((char) c);
                }

                if (c == -1) {
                    break;
                }

                // Display message to user
                //si.setText
                //System.out.writeLn("Message received - " + sb.toString ());
/*
                Alert a = new Alert ( "SpotCom Client", "Message received - " + sb.toString(), null, AlertType.ERROR);
                a.setTimeout(1000);
       // TODO:     a.setCommandListener (this);
                display.setCurrent (a);
*/

                // Parse command
                String command = new String(sb.toString());
                System.err.println(command);
                if(command.startsWith("GOT: "))
                {
                    System.err.println(command.substring(5));
                    RemotePlayer.play(command.substring(5));
                }
            }

            stop ();
            //si.setText ("Connection closed");
            //.out.writeln("Connection closed");
            f.removeCommand (sendCommand);
        }
        catch (ConnectionNotFoundException cnfe) {
            Alert a = new Alert (
                "Client",
                "Please run Server MIDlet first on port " + portString,
                null, AlertType.ERROR);
            a.setTimeout (Alert.FOREVER);
       // TODO:     a.setCommandListener (this);
            display.setCurrent (a);
        }
        catch (IOException ioe) {
            if (!stop) {
                ioe.printStackTrace ();
            }
        }
        catch (Exception e) {
            e.printStackTrace ();
        }
    }

   public void commandAction (Command c, Displayable s) {
/*        if ((c == sendCommand) && !parent.isPaused ()) {
            sender.send (tf.getString ());
        }

        if ((c == Alert.DISMISS_COMMAND) || (c == exitCommand)) {
            parent.notifyDestroyed ();
            parent.destroyApp (true);
        }*/
        if (c == sendCommand)
        {
            sender.send(tf.getString());
        }
    }

    /**
     * Close all open streams
     */
    public void stop () {
        try {
            stop = true;

            if (sender != null) {
                sender.stop ();
            }

            if (is != null) {
                is.close ();
            }

            if (os != null) {
                os.close ();
            }

            if (sc != null) {
                sc.close ();
            }
        }
        catch (IOException ioe) {
        }
    }
}
