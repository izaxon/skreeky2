package skreeky.app;

//import javax.microedition.io.ConnectionNotFoundException;
//import javax.microedition.io.Connector;
//import javax.microedition.io.SocketConnection;
//import javax.microedition.lcdui.*;

import java.io.BufferedInputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileNotFoundException;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.StringReader;
import java.io.UnsupportedEncodingException;
import java.net.*;
import java.util.*;
import org.apache.http.client.ClientProtocolException;
import org.apache.http.util.ByteArrayBuffer;

import android.app.AlertDialog;
import android.content.Intent;
import android.media.MediaPlayer;
import android.net.LocalSocket;
import android.net.Uri;
import android.os.Handler;
import android.os.Message;
import android.util.Xml.Encoding;

// TODO: merge with existing source
// TODO: call setRangeSlider from SkreekyMain
// TODO: make slider changeable
// TODO: save slider value between sessions?

public class SpotComClient implements Runnable/*, CommandListener*/ {
    //private SkreekyMain parent;

    //private boolean stop;
    private boolean quit;

    InputStream is;

    OutputStream os;
    Socket sc2;
    //LocalSocket sc;

	private String server = "skreeky.net";
	private int port = 443;
	private String baseServer;
	private int basePort;
	private String service = "http://skreeky.net/SpotComWS/Service1.asmx"; 
	private volatile String userId = "UNKNOWN";

	private double latitude = 0.0;
	private double longitude = 0.0;
	private boolean hasPosition = false;
	private int radius = 24000000;
	private String filter = "ALL";
	private String deviceId;
	private String languageId;

    private int totalClients = 0;
    private int clientsWithinMyRadius = 0;
    //private int preferredRadius = 1000;
    //private boolean canTalk = false;
    private boolean languageFilter = false;

    private volatile boolean isConnected = false;
    
    private MediaPlayer player = new MediaPlayer();

	private double sliderValue = 0;	// TODO: what should the default value be?    

	// Facebook data
	private String facebookID = "";
	private String[] facebookFriendIDs = null;
	
	private SkreekyMain main = null;
	
	private String lastGotMessage = "";
	
    private String photoFilter;
    private String photoUserId;
    private double photoLatitude;
    private double photoLongitude;

	// New handling of range slider
	private int ranges[] =
	{
	30,
	77,
	124,
	171,
	218,
	265,
	312,
	359,
	406,
	453,
	500,
	625,
	750,
	875,
	1000,
	1125,
	1250,
	1375,
	1500,
	1625,
	1750,
	1875,
	2000,
	2125,
	2250,
	2375,
	2500,
	2625,
	2750,
	2875,
	3000,
	5350,
	7700,
	10050,
	12400,
	14750,
	17100,
	19450,
	21800,
	24150,
	26500,
	28850,
	31200,
	33550,
	35900,
	38250,
	40600,
	42950,
	45300,
	47650,
	50000,
	297500,
	545000,
	792500,
	1040000,
	1287500,
	1535000,
	1782500,
	2030000,
	2277500,
	2525000,
	2772500,
	3020000,
	3267500,
	3515000,
	3762500,
	4010000,
	4257500,
	4505000,
	4752500,
	5000000,
	5250000,
	5500000,
	5750000,
	6000000,
	6250000,
	6500000,
	6750000,
	7000000,
	7250000,
	7500000,
	7750000,
	8000000,
	8250000,
	8500000,
	8750000,
	9000000,
	9250000,
	9500000,
	9750000,
	10000000,
	11822600,
	13645200,
	15467800,
	17290400,
	19113000,
	19113000,
	19113000,
	19113000,
	19113000,
	19113000,
	};

    // Need handler for MediaPlayer calls in the UI thread    
	final Handler handler = new Handler() {
		public void handleMessage(Message msg)
		{
            player.reset();
            try {
				player.setDataSource((String)msg.obj);
				player.prepare();
			} catch (IllegalArgumentException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			} catch (IllegalStateException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			} catch (IOException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}	// TODO: not working with WAV? Test MP3!
            player.start();
		}
	};
	
    // Need handler for showing photos in the UI thread    
	final Handler photoHandler = new Handler() {
		public void handleMessage(Message msg)
		{
			//String url = (String)msg.obj;
			String filename = (String)msg.obj;
			Intent intent = new Intent();
			intent.setAction(android.content.Intent.ACTION_VIEW);
			intent.setDataAndType(Uri.fromFile(new File(filename)), "image/jpg");
			main.startActivity(intent);		
		}
	};

	// Create runnable for posting    
/*	final Runnable playAudio = new Runnable() {        
		public void run() {            
            player.reset();
            player.setDataSource(message);	// TODO: not working with WAV? Test MP3!
            player.prepare();
            player.start();
		}    
	};*/	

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

    public SpotComClient (String server, int port, String deviceId, String languageId, SkreekyMain main)
    {
        this.port = port;
        this.server = new String(server);
        this.baseServer = new String(server);
        this.basePort = port;
        this.deviceId = new String(deviceId);
        this.languageId = new String(languageId);
        //this.player.reset();
        quit = false;
        this.main = main;
    }
    
    /**
     * Start the client thread
     */
    public void start () {
    	reset();
        Thread t = new Thread(this);
        t.start();
    }

    private void reset()
    {
        clientsWithinMyRadius = 0;
        totalClients = 0;
        lastGotMessage = "";
    }
    
    private void send(String msg, OutputStream stream)
    {
        StringReader sr = new StringReader(msg + "\n");
        //char buffer[] = new char[1024];
        try {
			while(true)
			{
				//int len = sr.read(buffer, 0, buffer.length);
				//stream.write(buffer, 0, len);
				int ch = sr.read();
				if(ch == -1)
				{
					break;
				}
				stream.write(ch);
			}
	        stream.flush();
		} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
    }
    
    private void sendInfo(OutputStream stream)
    {
    	if(!quit)
    	{
	    	hasPosition = (latitude != 0.0);
	    	radius = (int)calculateRange();
	    	String command = "INFO: " + String.valueOf(latitude) + "," + String.valueOf(longitude) + "," + String.valueOf(radius) + ",MP3," + getFilter() + "," + (hasPosition ? "1":"0");
	        System.err.println(command);
	        if(stream != null)
	        {
	        	send(command, stream);
	        }
    	}
    }
    
    public void sendInfo()
    {
    	sendInfo(os);
    }
    
    public void setChannel(String channelName)
    {
    	this.filter = channelName;
    }
    
    public String getChannel()
    {
    	return new String(this.filter);
    }
    
    public void setLanguageFilter(boolean bLangFilter)
    {
    	this.languageFilter = bLangFilter;
    }
    
    public double getLatitude()
    {
    	return latitude;
    }
    
    public double getLongitude()
    {
    	return longitude;
    }
    
    public String getUserId()
    {
    	return userId;
    }
    
    public String getFilter()
    {
    	if(languageFilter)
    	{
    		return filter + "-" + Locale.getDefault().getLanguage();
    	}
    	else
    	{
    		return filter;
    	}
    }

    public int getPeers()
    {
    	return Math.max(0, this.clientsWithinMyRadius - 1);
    }
    
    public int getUsers()
    {
    	return this.totalClients;
    }
    
    public boolean getConnected()
    {
    	return isConnected;
    }
    
    public void setLocation(double latitude, double longitude) 
    {
    	this.latitude = latitude;
    	this.longitude = longitude;
    }
    
    public void setFacebookInfo(String id, String[] friendIDs)
    {
    	facebookID = new String(id);
    	facebookFriendIDs = new String[friendIDs.length];
    	for(int n = 0; n < friendIDs.length; n++)
    	{
    		facebookFriendIDs[n] = new String(friendIDs[n]);
    	}
    }
    
    public void run() {
        //String portString = String.valueOf (port);
        Timer infoTimer = new Timer();
        InfoTimerClass itc = new InfoTimerClass(this);
        boolean heloSent = false;
        boolean facebookSent = false;
        try { 	 	
            System.err.println("Started");
                     /*        Alert b = new Alert ( "SpotCom Client", "Connected to server on port " + portString, null, AlertType.ERROR);
                b.setTimeout(1000);
       // TODO:     a.setCommandListener (this);
                display.setCurrent (b);*/

        	sc2 = new Socket(server, port);
//        	sc = new LocalSocket();
//        	sc.connect(new LocalSocketAddress("socket://" + server + ":" + portString));
            //si.setText ("Connected to server on port " + portString);
            //System.out.writeln("Connected to server on port " + portString);
            is = sc2.getInputStream();
            os = sc2.getOutputStream();
            isConnected = true;
            // Start the thread for sending messages - see Sender's main
            // comment for explanation
            //sender = new Sender (os);

            // Loop forever, receiving data
            while (!quit) {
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

                // Parse command
                String command = new String(sb.toString());
                System.err.println(command);
                if(command.startsWith("GOT: "))
                {
                	// TODO: check if it is a message from self?
                	String message = command.substring(5);
                	System.err.println(message);
                	if(message.indexOf(userId) == -1)
                	{
                		// Play audio in UI thread
                		Message msg = new Message();
                		msg.obj = message;
                		handler.dispatchMessage(msg);
                		lastGotMessage = new String(message);
                	}
                }
                else if(command.startsWith("FOTO: "))
                {
                	String url = command.substring(5);
                	//if(url.indexOf(userId) == -1)
                	{
                		File temp = File.createTempFile("photo", ".jpg");
                		String tempPath = temp.getAbsolutePath();
                		DownloadFromUrl(url, tempPath);

                		// Show photo in UI thread
                		Message msg = new Message();
                		msg.obj = tempPath;
                		photoHandler.dispatchMessage(msg);
                	}
                }
                else if(command.startsWith("HELO: "))
                {
                	// TODO: parse HLEO
                	// HELO: skreeky.com,81,http://skreeky.com/SpotComWS/Service1.asmx,95fee005-7916-4320-a448-f27af48cce49
                	//send("HELO: Android,1\n", os);
                	String param[] = command.substring(6).split(",");
                	if(!param[0].equals(server) ||
                			Integer.parseInt(param[1]) != port ||
                			!param[2].equals(service))
                	{
                		// TODO: set reconnect flag? exit this?
                    	server = new String(param[0]);
                    	port = Integer.parseInt(param[1]);
                    	service = new String(param[2]); 
                	}
                	userId = new String(param[3]);
                	//System.err.println("UserID = " + userId);
                	
                	// Check if photo is pending?
                	//checkPhotoBuffer();
                }
                else if(command.startsWith("STAT: "))
                {
                	// STAT: 3,1,HOTLINE,10000,1
                	String param[] = command.substring(6).split(",");
                	
                    totalClients = Integer.parseInt(param[0]);
                    clientsWithinMyRadius = Integer.parseInt(param[1]);
                    // TODO: not used at the moment int preferredRadius = Integer.parseInt(param[3]);
                    // TODO: int canTalk01 = Integer.parseInt(param[4]);
                	// TODO: canTalk = (canTalk01 != 0 ? true:false);
                }
                else if(command.startsWith("MSG: "))
                {
                	main.displayPopup(command.substring(5));
                }
                
                if(!heloSent)
                {
                	// "HELO: Android,2," + language + "," + deviceID + ",MP3";
                	send("HELO: Android,8," + languageId + "," + deviceId + ",MP3\n", os);
                	heloSent = true;
                	sendInfo(os);
                	infoTimer.schedule(itc, 10, 10000);
                }
                
                if(!facebookSent && !facebookID.equals(""))
                {
                	try
                	{
                		facebookSent = true;
	                	send("FBID: " + facebookID, os);
	                	for(int n = 0; n < facebookFriendIDs.length; n++)
	                	{
	                		send("FBFR: " + facebookFriendIDs[n], os);
	                	}
                	}
                	catch(Exception ex)
                	{
                		facebookSent = false;
                	}
                }
            }

            infoTimer.cancel();
            itc.cancel();
            infoTimer = null;
            itc = null;
            stop();
            //si.setText ("Connection closed");
            //.out.writeln("Connection closed");
            //f.removeCommand (sendCommand);
        }
        catch (Exception ex) {
            infoTimer.cancel();
            itc.cancel();
            infoTimer = null;
            itc = null;
            // Bugfix: reset original server 
            server = new String(baseServer);
            port = basePort;
            stop();
            //System.err.println("Error: " + ex.getMessage());
            /*            Alert a = new Alert (
                "Client",
                "Please run Server MIDlet first on port " + portString,
                null, AlertType.ERROR);
            a.setTimeout (Alert.FOREVER);
       // TODO:     a.setCommandListener (this);
            display.setCurrent (a);*/
        }
/*        catch (IOException ioe) {
            if (!stop) {
                ioe.printStackTrace ();
            }
        }
        catch (Exception e) {
            e.printStackTrace ();
        }*/
        try
        {
        	Thread.sleep(5000);
        }
        catch(Exception ex)
        {
        }
        if(!quit)
        {
            System.err.println("Restarting...");
        	start();
        }
        else
        {
            System.err.println("Quitting client thread");
        }
    }

    /*
   public void commandAction (Command c, Displayable s) {
        if (c == sendCommand)
        {
            sender.send(tf.getString());
        }
    }
*/
    /*
    private void checkPhotoBuffer()
    {
    	if(photo != null)
    	{
    		System.err.println("About to send photo!");
    		// Move data to new buffer
        	byte[] buffer = new byte[photo.length];
    		System.arraycopy(photo, 0, buffer, 0, photo.length);
    		
    		// Mark photo as null (=ready for new photos)
    		photo = null;
    		
    		// Send photo
    		sendPhotoFileInternal(buffer);
    	}
    }
    */
    public void preparePhoto(String filter, String userId, double latitude, double longitude)
    {
        this.photoFilter = new String(filter);
        this.photoUserId = new String(userId);
        this.photoLatitude = latitude;
        this.photoLongitude = longitude;
    }
    
    /**
     * Close all open streams
     */
    public void stop () {
        try {
        	if(isConnected)
        	{
	            //stop = true;
	            isConnected = false;
	            clientsWithinMyRadius = 0;
	            totalClients = 0;
	/*
	            if (sender != null) {
	                sender.stop ();
	            }
	*/
	            if (is != null) {
	                is.close ();
	                is = null;
	            }
	
	            if (os != null) {
	                os.close ();
	                os = null;
	            }
	
	            if (sc2 != null) {
	                sc2.close ();
	                sc2 = null;
	            }
        	}
        }
        catch (IOException ioe) {
        }
    }
    
    public void restart()
    {
    	quit = false;
    	start();
    }
    
    public void quit()
    {
    	quit = true;
    }

    public void sendAudioFile(String path) 
    {
    	try {
    		// Read file
    		FileInputStream file = new FileInputStream(path);
    		int length = file.available();
    		System.err.println("Audio length = " + Integer.toString(length));
    		byte buffer[] = new byte[length];
    		file.read(buffer);
    		file.close();
    		
            Thread sendThread = new Thread( (new SendRunnable(buffer) {
                public void run() {
                	try
                	{

	            		// Create XML content
	            		String data = String.format(Locale.ENGLISH, "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\"><soap12:Body><Upload xmlns=\"http://skreeky.com\"><username>%s</username><latitude>%f</latitude><longitude>%f</longitude><audioFile>%s</audioFile><filter>%s</filter></Upload></soap12:Body></soap12:Envelope>",
	            				userId, 
	            				latitude,
	            				longitude,
	            				new String(Base64.encode(buffer)),
	            				getFilter());
	        	    	URL url;
	        			url = new URL(service);
	        			HttpURLConnection con;
	        			con = (HttpURLConnection)url.openConnection();
	        			con.setRequestMethod("POST");
	        	    	con.setDoOutput(true);
	        	    	con.addRequestProperty("Content-Type", "application/soap+xml; charset=utf-8");
	        	    	con.addRequestProperty("Content-Length", String.valueOf(data.length()));
	        	    	byte[] buffer2;
	        			buffer2 = data.getBytes(Encoding.UTF_8.name());
	        			con.getOutputStream().write(buffer2, 0, buffer2.length);
	        			con.connect();
	        			//String response = con.getResponseMessage();
	        			con.getResponseMessage();
	        			//String resp2 = response + ":";
	        		} catch (ProtocolException e) {
	        			// TODO Auto-generated catch block
	        			e.printStackTrace();
	        		} catch (UnsupportedEncodingException e) {
	        			// TODO Auto-generated catch block
	        			e.printStackTrace();
	        		} catch (IOException e) {
	        			// TODO Auto-generated catch block
	        			e.printStackTrace();
	        		}
                }
            }
    	));

        sendThread.start();

	} catch (ProtocolException e) {
		// TODO Auto-generated catch block
		e.printStackTrace();
	} catch (UnsupportedEncodingException e) {
		// TODO Auto-generated catch block
		e.printStackTrace();
	} catch (IOException e) {
		// TODO Auto-generated catch block
		e.printStackTrace();
	}
    }
    
    /*public void sendPhotoFile(byte[] buffer)
    {
    	photo = new byte[buffer.length];
		System.arraycopy(buffer, 0, photo, 0, buffer.length);
    }*/
    
    public void sendPhotoFile(byte[] buffer) 
    {
    	Thread sendPhotoThread = new Thread((new SendRunnable(buffer) {
            public void run() {
            	try
            	{
            		StringBuilder sb = new StringBuilder();
            		String bufStr = new String(Base64.encode(buffer));
            		
            		sb.append("<?xml version=\"1.0\" encoding=\"utf-8\"?><soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\"><soap12:Body><SharePhoto xmlns=\"http://skreeky.com\"><username>")
            			.append(photoUserId)
            			.append("</username><latitude>")
            			.append(String.format(Locale.ENGLISH, "%f", photoLatitude))
            			.append("</latitude><longitude>")
            			.append(String.format(Locale.ENGLISH, "%f", photoLongitude))
            			.append("</longitude><photoFile>")
            			.append(bufStr)
            			.append("</photoFile><filter>")
            			.append(photoFilter)
            			.append("</filter><ext>jpg</ext></SharePhoto></soap12:Body></soap12:Envelope>");
            		/*// Create XML content
		    		String data = String.format(Locale.ENGLISH, "<?xml version=\"1.0\" encoding=\"utf-8\"?><soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\"><soap12:Body><SharePhoto xmlns=\"http://skreeky.com\"><username>%s</username><latitude>%f</latitude><longitude>%f</longitude><photoFile>%s</photoFile><filter>%s</filter><ext>jpg</ext></SharePhoto></soap12:Body></soap12:Envelope>",
		    				userId, 
		    				latitude,
		    				longitude,
		    				new String(Base64.encode(buffer)),
		    				getFilter());*/
			    	URL url;
					url = new URL(service);
					HttpURLConnection con;
					con = (HttpURLConnection)url.openConnection();
					con.setRequestMethod("POST");
			    	con.setDoOutput(true);
			    	con.addRequestProperty("Content-Type", "application/soap+xml; charset=utf-8");
			    	con.addRequestProperty("Content-Length", String.valueOf(sb.length()));
			    	byte[] buffer2;
					buffer2 = sb.toString().getBytes(Encoding.UTF_8.name());
					con.getOutputStream().write(buffer2, 0, buffer2.length);
					con.connect();
					//String response = con.getResponseMessage();
					con.getResponseMessage();
					//String resp2 = response + ":";
				} catch (ProtocolException e) {
					// TODO Auto-generated catch block
					e.printStackTrace();
				} catch (UnsupportedEncodingException e) {
					// TODO Auto-generated catch block
					e.printStackTrace();
				} catch (IOException e) {
					// TODO Auto-generated catch block
					e.printStackTrace();
				}
            }
		}));
		sendPhotoThread.start();
    }

    public void sendAudioFileOLD(String path) 
    {
    	try {
    		FileInputStream file = new FileInputStream(path);
    		int length = file.available();
    		byte buffer[] = new byte[length];
    		file.read(buffer);
    		file.close();

    		String xml = String.format("<?xml version=\"1.0\" encoding=\"utf-8\"?><soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\"><soap12:Body><Upload xmlns=\"http://skreeky.com\"><username>%s</username><latitude>%f</latitude><longitude>%f</longitude><audioFile>%s</audioFile><filter>%s</filter></Upload></soap12:Body></soap12:Envelope>",
    				userId, 
    				latitude,
    				longitude,
    				new String(Base64.encode(buffer)),
    				filter);

    		//HTTPPoster post = new HTTPPoster();
    		Map<String, String> pairs = new HashMap<String, String>(); 
    		pairs.put("Content-Type", "application/soap+xml; charset=utf-8"); 
    		pairs.put("Content-Length", String.format("%d", xml.length()));
    		try {
    			//post.doPost(service, pairs/* TODO: , xml*/);
    			HTTPPoster.doPost(service, pairs/* TODO: , xml*/);
    		} catch (ClientProtocolException e) {
    			// TODO Auto-generated catch block
    			e.printStackTrace();
    		} catch (IOException e) {
    			// TODO Auto-generated catch block
    			e.printStackTrace();
    		}
    	} catch (FileNotFoundException e1) {
    		// TODO Auto-generated catch block
    		e1.printStackTrace();
    	} catch (IOException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}
    }
	
    public void setSliderValue(double value)
    {
		this.sliderValue = value;
    }
    
    private double calculateRange()
	{
		double range = ranges[(int)sliderValue];
 		if(range >= 19113000) 
		{
			range = 24000000;
		}
		else
		{
			if(range < 1000)
			{
				range = Math.round(range / 10) * 10;
			}
			else if(range < 10000)
			{
				range = Math.round(range / 100) * 100;
			}
			else if(range < 100000)
			{
				range = Math.round(range / 1000) * 1000;
			}
			else if(range < 1000000)
			{
				range = Math.round(range / 10000) * 10000;
			}
			else if(range < 10000000)
			{
				range = Math.round(range / 100000) * 100000;
			}
			else if(range < 100000000)
			{
				range = Math.round(range / 1000000) * 1000000;
			}
			else if(range < 1000000000)
			{
				range = Math.round(range / 10000000) * 10000000;
			}
		}
		
		return range;
	}

	public String getRadiusAsString()
	{
		double range = calculateRange();
 		if(range >= 19113000) 
		{
			range = 24000000;
			return "INF";
		}
		else
		{
			if(range >= 1000.0)
			{
				return String.format("%.0f km", range / 1000);
			}
			else
			{
				return String.format("%.0f m", range);
			}
		}
	}
	
	public void repeat()
	{
		if(lastGotMessage.length() != 0)
		{
    		// Play audio in UI thread
    		Message msg = new Message();
    		msg.obj = lastGotMessage;
    		handler.dispatchMessage(msg);
		}
	}
	
	public void block()
	{
		if((lastGotMessage.length() != 0) && isConnected)
		{
			send("BLCK: " + lastGotMessage, os);
		}
	}
	
	private void DownloadFromUrl(String imageURL, String fileName) 
	{ 
		try {
			URL url = new URL(imageURL); 
			File file = new File(fileName);
		 
			/* Open a connection to that URL. */
			URLConnection ucon = url.openConnection();
			/*
			 * Define InputStreams to read from the URLConnection.
			 */
			InputStream is = ucon.getInputStream();
			BufferedInputStream bis = new BufferedInputStream(is);
			/*
			 * Read bytes to the Buffer until there is nothing more to read(-1).
			 */
			ByteArrayBuffer baf = new ByteArrayBuffer(50);
			int current = 0;
			while ((current = bis.read()) != -1) {
				baf.append((byte) current);
			}
		 
			/* Convert the Bytes read to a String. */
			FileOutputStream fos = new FileOutputStream(file);
			fos.write(baf.toByteArray());
			fos.close();
		} 
		catch (IOException e) 
		{
		}
	}
	
	public abstract class SendRunnable implements Runnable
	{
		public byte[] buffer;
				
		public SendRunnable(byte[] buffer)
		{
			this.buffer = new byte[buffer.length];
			System.arraycopy(buffer, 0, this.buffer, 0, buffer.length);
		}
		
		public abstract void run();
	}

	public abstract class SendRunnable2 implements Runnable
	{
		public byte[] buffer;
		public String userId;
		public String filter;
		public double latitude;
		public double longitude;
		
		public SendRunnable2(byte[] buffer, String userId, String filter, double latitude, double longitude)
		{
			this.buffer = new byte[buffer.length];
			System.arraycopy(buffer, 0, this.buffer, 0, buffer.length);
			this.userId = new String(userId);
			this.filter = new String(filter);
			this.latitude = latitude;
			this.longitude = longitude;
		}
		
		public abstract void run();
	}
}
