package hello;

import javax.microedition.midlet.*;
import javax.microedition.lcdui.*;

public class HelloMIDlet extends MIDlet implements CommandListener, ItemCommandListener {

    private Command exitCommand; // The exit command
    private Command talkCommand;
    private Display display;     // The display for this MIDlet
    private static final Command CMD_TALK = new Command ("TALK", Command.ITEM, 1);
    private SpotComClient client;

    public HelloMIDlet() {
        display = Display.getDisplay(this);
        exitCommand = new Command("Exit", Command.EXIT, 1);
        talkCommand = new Command("TALK", Command.OK, 0);
        client = new SpotComClient("izaxon.net", 81);
    }

    public void startApp() {
        /*display = Display.getDisplay (this);

        Form mainForm = new Form ("String Item Demo");
        mainForm.append ("This is a simple label");

        StringItem item =
            new StringItem ("This is a StringItem label: ", "This is the StringItems text");
        mainForm.append (item);
        item = new StringItem ("Short label: ", "text");
        mainForm.append (item);
        item = new StringItem ("Hyper-Link ", "hyperlink", Item.HYPERLINK);
       // item.setDefaultCommand (CMD_GO);
        item.setItemCommandListener (this);
        mainForm.append (item);
        item = new StringItem ("Button ", "Button", Item.BUTTON);
        item.setDefaultCommand (CMD_TALK);
        item.setItemCommandListener (this);
        mainForm.append (item);
       // mainForm.addCommand (CMD_EXIT);
        mainForm.setCommandListener (this);
        display.setCurrent (mainForm);

        return;
        */

        client.start();

        //display = Display.getDisplay (this);
        Form mainForm = new Form ("SpotCom Client");
        //TextBox t = new TextBox("Hello", "Hello, World!", 256, 0);
        //StringItem button = new StringItem ("", "TALK", Item.BUTTON);
        mainForm.addCommand(exitCommand);
        mainForm.setCommandListener(this);
        mainForm.addCommand(talkCommand);

        StringItem numberOfClients = new StringItem ("Total: ", "2");
        mainForm.append (numberOfClients);
        StringItem numberOfPeers = new StringItem ("Peers: ", "1");
        mainForm.append (numberOfPeers);
        //button.setItemCommandListener(this);
        //button.setDefaultCommand (CMD_TALK);
        //t.addCommand(button);
        //display.appendItem(button);
        //display.setCurrentItem(button);
        display.setCurrent(mainForm);
    }

    public void pauseApp() {
    }

    public void destroyApp(boolean unconditional) {
    }

    public void commandAction(Command c, Displayable s) {
        if (c == exitCommand) {
            destroyApp(false);
            notifyDestroyed();
        }
        else if (c == talkCommand)
        {
            // TODO: implement TALK
            // 1. audio record
            // 2. web service upload
        }
    }

    public void commandAction (Command c, Item item) {
/*        if (c == CMD_GO) {
            String text = "Go to the URL...";
            Alert a = new Alert ("URL", text, null, AlertType.INFO);
            display.setCurrent (a);
        }
        else if (c == CMD_PRESS) {
            String text = "Do an action...";
            Alert a = new Alert ("Action", text, null, AlertType.INFO);
            display.setCurrent (a);
        }*/
    }
}
