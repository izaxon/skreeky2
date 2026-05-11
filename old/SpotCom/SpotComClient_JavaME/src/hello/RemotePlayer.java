/*
 * To change this template, choose Tools | Templates
 * and open the template in the editor.
 */

package hello;

import javax.microedition.lcdui.*;
import javax.microedition.media.Manager;
import javax.microedition.media.MediaException;
import javax.microedition.media.Player;
import javax.microedition.media.PlayerListener;
import javax.microedition.media.control.VideoControl;
import javax.microedition.midlet.MIDlet;
import java.io.*;
import java.util.Enumeration;
import java.util.Vector;

import javax.microedition.io.*;
import javax.microedition.midlet.*;
import javax.microedition.media.*;
import javax.microedition.media.control.*;
import javax.microedition.rms.*;
/**
 *
 * @author Johan
 */
public class RemotePlayer {

    public static void play(String url)
    {
        try {
            System.out.println("connecting:" + url);
            //String url = "http://izaxon.net/SpotComWS/files/11505867-13f4-4580-8a51-79a64fd9cd7f_5765726_1196376_00009.wav";
            HttpConnection con= (HttpConnection)Connector.open(new String(url));
            System.out.println("open");
            InputStream is = con.openInputStream();
            System.err.println("stream");
            // Storing Audio in the RMS......
            java.io.ByteArrayOutputStream bstr = new ByteArrayOutputStream();
            System.err.println("receiving");
            int ch;
            while((ch = is.read())!= -1)
                bstr.write(ch);
            byte [] byteAudio = bstr.toByteArray();
            RecordStore rs = RecordStore.openRecordStore("Audio_Rec",true);
            int recid;
            recid = rs.addRecord(byteAudio,0,byteAudio.length);
            System.err.println("Received audio file of length " + byteAudio.length);
            // TO get an Audio from RMS............
            InputStream is1 = new ByteArrayInputStream(rs.getRecord(recid));
            Player player = Manager.createPlayer(is1,"audio/x-wav");
            player.realize();
            VolumeControl vc = (VolumeControl)player.getControl("VolumeControl");
            if(vc!=null) {
                vc.setLevel(100);
            }
            player.prefetch();
            player.start();
        } catch (Exception e) {
            //showException(e);
            return;
        }
    }
}
