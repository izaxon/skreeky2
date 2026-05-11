package skreeky.app;

import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.FileInputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.ObjectInputStream;
import java.io.ObjectOutputStream;
import java.net.MalformedURLException;
import java.util.List;
import java.util.Locale;
import java.util.Timer;
import java.util.TimerTask;

import org.json.JSONArray;
import org.json.JSONException;
import org.json.JSONObject;

import android.app.Activity;
import android.app.AlertDialog;
import android.content.*;
import android.content.pm.PackageManager;
import android.content.res.Configuration;
import android.graphics.Bitmap;
import android.graphics.ImageFormat;
import android.hardware.Camera;
import android.hardware.Camera.PictureCallback;
import android.location.GpsStatus;
import android.location.Location;
import android.location.LocationListener;
import android.location.LocationManager;
import android.media.AudioManager;
import android.net.Uri;
import android.os.Bundle;
import android.os.Environment;
import android.os.Handler;
import android.provider.MediaStore;
import android.telephony.TelephonyManager;
import android.util.Log;
import android.view.Menu;
import android.view.MenuItem;
import android.view.MotionEvent;
import android.view.Surface;
import android.view.SurfaceHolder;
import android.view.SurfaceView;
import android.view.View;
import android.view.View.OnClickListener;
import android.view.View.OnTouchListener;
import android.widget.*;
import android.widget.AdapterView.OnItemSelectedListener;
import android.widget.CompoundButton.OnCheckedChangeListener;

import com.facebook.android.*;
import com.facebook.android.Facebook.DialogListener;

public class SkreekyMain extends Activity implements GpsStatus.Listener, LocationListener  {

    private SpotComClient client;
	//private AudioRecorder recorder;
	private AudioRecorder2 recorder;
	private Timer timer;
	private final int MENU_QUIT = 1;
	private final int MENU_ABOUT = 2;
	private Spinner spinnerChannel;
	private CheckBox languageFilter;
	private TextView textStatus;
	private TextView textRange;
	private String strRange = "";
	//private boolean quit = false;
	private ImageView iconGpsOn;
	private ImageView iconGpsOff;
	private ImageView iconConnectedOn;
	private ImageView iconConnectedOff;
	private Button buttonInvite;
	private Button buttonDislike;
	private Button buttonRepeat;
	private Button buttonPhoto;
	private Button buttonTalk;
	private LocationManager lm;
	//private SurfaceView surface;
	//private LocationListener locationListener;
	private boolean gpsFix = false;
	
	// Facebook...see http://github.com/mbeelv/facebook-android-sdk 
	private String facebookID = "";
	private Facebook facebook = null;
	private String[] facebookFriendIDs = null;
	private AsyncFacebookRunner fbAsyncRunner;
	public static final String APP_ID = "133028176710669";
    //private static final String[] PERMISSIONS = new String[] { /*"publish_stream", *//*"read_stream"*//*, "offline_access"*/};	// TODO: change to read friends list only!
    // http://github.com/facebook/facebook-android-sdk/issues#issue/36
    private static final String[] PERMISSIONS = new String[] { /*"publish_stream", *//*"read_stream"*//*, "offline_access"*/};	// TODO: change to read friends list only!
    private boolean connectingToFacebook = false;
    private static final int operatorIndex = 0;
    private static final int CAMERA_REQUEST = 1888; 

    private String photoFilter;
    private String photoUserId = "";
    private double photoLatitude = 0;
    private double photoLongitude = 0;
    
    //private Camera camera = null;
    //private Context savedContext;
    //private Preview mPreview;
    // Need handler for callbaStartcks to the UI thread    
	final Handler handler = new Handler();    
	// Create runnable for posting    
	final Runnable updateUI = new Runnable() {        
		public void run() {            
			updateStatusText();   
			updateIcons();
			updateButtons();
		}    
	};	
	/*
	class Preview extends SurfaceView implements SurfaceHolder.Callback {
		  SurfaceHolder mHolder;
		  Camera mCamera;

		  Preview(Context context) {
		      super(context);
		    
		      // Install a SurfaceHolder.Callback so we get notified when the
		      // underlying surface is created and destroyed.
		      mHolder = getHolder();
		      mHolder.addCallback(this);
		      mHolder.setType(SurfaceHolder.SURFACE_TYPE_PUSH_BUFFERS);
		  }

		  public void surfaceCreated(SurfaceHolder holder) {
		      // The Surface has been created, acquire the camera and tell it where
		      // to draw.
		      mCamera = Camera.open();
		      try {
		         mCamera.setPreviewDisplay(holder);
		      } catch (IOException exception) {
		          mCamera.release();
		          mCamera = null;
		          // TODO: add more exception handling logic here
		      }
		  }

		  public void surfaceDestroyed(SurfaceHolder holder) {
		      // Surface will be destroyed when we return, so stop the preview.
		      // Because the CameraDevice object is not a shared resource, it's very
		      // important to release it when the activity is paused.
		      mCamera.stopPreview();
		      mCamera = null;
		  }

		  public void surfaceChanged(SurfaceHolder holder, int format, int w, int h) {
		      // Now that the size is known, set up the camera parameters and begin
		      // the preview.
		      Camera.Parameters parameters = mCamera.getParameters();
		      parameters.setPreviewSize(w, h);
		      mCamera.setParameters(parameters);
		      mCamera.startPreview();
		  }

		}*/
	private void updateButtons()
	{
		boolean connected = client.getConnected();
		buttonRepeat.setEnabled(connected);
		buttonDislike.setEnabled(connected);
		buttonPhoto.setEnabled(connected);
	}

	private void updateIcons()
	{
		boolean gps = gpsFix;
		boolean connected = client.getConnected();
		if(connected)
		{
			iconConnectedOn.setVisibility(ImageView.VISIBLE);
			iconConnectedOff.setVisibility(ImageView.GONE);
		}
		else
		{
			iconConnectedOn.setVisibility(ImageView.GONE);
			iconConnectedOff.setVisibility(ImageView.VISIBLE);
		}
		if(gps)
		{
			iconGpsOn.setVisibility(ImageView.VISIBLE);
			iconGpsOff.setVisibility(ImageView.GONE);
		}
		else
		{
			iconGpsOn.setVisibility(ImageView.GONE);
			iconGpsOff.setVisibility(ImageView.VISIBLE);
		}
	}
	
    public void onConfigurationChanged(Configuration newConfig) {
		if(operatorIndex == 5) 
		{
			newConfig.locale = new Locale("ar");
		}
        super.onConfigurationChanged(newConfig);
        Locale.setDefault(newConfig.locale);
        getBaseContext().getResources().updateConfiguration(newConfig, getResources().getDisplayMetrics());
    }

	private void updateStatusText()
	{
    	String text = getString(R.string.PeersUsers, client.getPeers(), client.getUsers());
    	textStatus.setText(text);
	}
		
    // Create an anonymous implementation of OnClickListener
    private OnClickListener mCorkyListener = new OnClickListener() {
        public void onClick(View v) {
    		// TODO: stop recording
    		//stopRecording();
    		// TODO: upload audio file
    		//client.sendAudioFile(recorder.getPath());
        }
    };

    private OnClickListener repeatListener = new OnClickListener() {
    	public void onClick(View v) {
    		displayAlert(getString(R.string.Replay), getString(R.string.AboutToReplay));
    		client.repeat();
    	}
    };
    
    protected void onActivityResult(int requestCode, int resultCode, Intent data) {
    	/*try {
			Thread.sleep(5000);
		} catch (InterruptedException e) {
			// TODO Auto-generated catch block
			e.printStackTrace();
		}*/
    	if ((requestCode == CAMERA_REQUEST) && (resultCode == Activity.RESULT_OK)) {
    		
    		//displayAlert("Photo", "Photo has been sent to peers within range on your current channel.");
        	Bundle extras = data.getExtras();
        	Bitmap image = (Bitmap) extras.get("data");
        	ByteArrayOutputStream bos = new ByteArrayOutputStream();
        	image.compress(Bitmap.CompressFormat.JPEG, 100, bos);
        	byte[] imageData = bos.toByteArray();
        	client.preparePhoto(photoFilter, photoUserId, photoLatitude, photoLongitude);
        	client.sendPhotoFile(imageData);
        	/*
        	// Get the dimensions of the View
    	    int targetW = 320;
    	    int targetH = 240;
    	  
    	    // Get the dimensions of the bitmap
    	    BitmapFactory.Options bmOptions = new BitmapFactory.Options();
    	    bmOptions.inJustDecodeBounds = true;
    	    BitmapFactory.decodeFile(mCurrentPhotoPath, bmOptions);
    	    int photoW = bmOptions.outWidth;
    	    int photoH = bmOptions.outHeight;
    	  
    	    // Determine how much to scale down the image
    	    int scaleFactor = Math.min(photoW/targetW, photoH/targetH);
    	  
    	    // Decode the image file into a Bitmap sized to fill the View
    	    bmOptions.inJustDecodeBounds = false;
    	    bmOptions.inSampleSize = scaleFactor;
    	    bmOptions.inPurgeable = true;
    	  
    	    Bitmap bitmap = BitmapFactory.decodeFile(mCurrentPhotoPath, bmOptions);
    	    mImageView.setImageBitmap(bitmap);
    	    */
        	//displayAlert("Photo", "Photo has been sent to peers within range on your current channel.");
         }
    }
    // http://developer.android.com/training/camera/photobasics.html#TaskPhotoView
    /* public static boolean isIntentAvailable(Context context, String action) {
        final PackageManager packageManager = context.getPackageManager();
        final Intent intent = new Intent(action);
        List<ResolveInfo> list = packageManager.queryIntentActivities(intent, PackageManager.MATCH_DEFAULT_ONLY);
        return list.size() > 0;
    }*/
    
    private OnClickListener photoListener = new OnClickListener() {
    	public void onClick(View v) {
    		// http://developer.android.com/training/camera/photobasics.html#TaskPhotoView
    		/*if(SkreekyMain.isIntentAvailable(context, action))*/
    		Intent takePictureIntent = new Intent(MediaStore.ACTION_IMAGE_CAPTURE);
    		/*File image=new File(Environment.getExternalStorageDirectory(),"PhotoContest.jpg");
    		takePictureIntent.putExtra(MediaStore.EXTRA_OUTPUT, Uri.fromFile(image));
            *///imageUri=Uri.fromFile(image);
			startActivityForResult(takePictureIntent, CAMERA_REQUEST);
			
			/*
    		//displayAlert("Photo", "About to take picture");
    	    // http://p2p.wrox.com/book-professional-android-application-development-isbn-978-0-470-34471-2/72528-article-using-android-camera.html
    		try
    		{
    			//displayAlert("Photo Debug", "Opening camera.");
	    		Camera camera = Camera.open(0);
    			//displayAlert("Photo Debug", "Camera opened.");
	    		if(camera != null)
	    		{
	    			try
	    			{
		    			//displayAlert("Photo Debug", "Preparing to take picture.");
	
		    			Camera.Parameters parameters = camera.getParameters();
		    			parameters.setPictureFormat(ImageFormat.JPEG); 
		    			//parameters.setPictureSize(320, 240);
		    			camera.setParameters(parameters);
	
		    			// http://stackoverflow.com/questions/9744790/android-possible-to-camera-capture-without-a-preview
	      			    // here, the unused surface view and holder
		                SurfaceView dummy = new SurfaceView(savedContext);
		                camera.setPreviewDisplay(surface.getHolder());//(dummy.getHolder());
		                camera.startPreview();
		    			//camera.setPreviewCallback(null);
		    			//displayAlert("Photo Debug", "Taking picture.");
		    			camera.takePicture(null, null, jpegCallback); 
		    			//displayAlert("Photo Debug", "Picture taken.");
	    			}
	    			catch(Exception ex)
	    			{
	    				throw ex;
	    			}
	    			finally
	    			{
	    				camera.release();
	    			}
	    		}
	    		else
	    		{
	            	displayAlert("Photo Error", "No mobile camera found.");
	    		}
    		}
    		catch (Exception ex)
    		{
            	displayAlert("Photo Error", "Failed to access phone camera.");
    		}    	
    	*/
    	}
    	/*
    	ShutterCallback shutterCallback = new ShutterCallback() 
    	{  
    		public void onShutter() {    
    			// TODO Do something when the shutter closes.  
    		}
    	}; 
    		
    	PictureCallback rawCallback = new PictureCallback() 
    	{  
    		public void onPictureTaken(byte[] _data, Camera _camera) 
    		{    
    			// TODO Do something with the image RAW data.  
    		}
    	}; */
    			
    	PictureCallback jpegCallback = new PictureCallback() 
    	{  
    		public void onPictureTaken(byte[] _data, Camera _camera) 
    		{    
    			// TODO Do something with the image JPEG data.
    			//displayAlert("Photo Debug", "About to send photo.");
    			client.sendPhotoFile(_data);
            	displayAlert(getString(R.string.Photo), getString(R.string.PhotoSent));
    		}
    	};
    };
    
    private OnClickListener inviteListener = new OnClickListener() {
    	public void onClick(View v) {
    		Intent sendIntent = new Intent(Intent.ACTION_VIEW);
            String body = getString(R.string.Share, client.getChannel());
            if(isFacebookChannelActive() && hasFacebookInfo())
            {
            	body = getString(R.string.Share2, client.getChannel());
                try 
                { 
                    Bundle parameters = new Bundle(); 
                    parameters.putString("message", body); // post to the wall 
                    facebook.dialog(buttonInvite.getContext(), "stream.publish", parameters, null);// "stream.publish" is an API call 
                } 
                catch (Exception e) 
                { 
                    // TODO: handle exception 
                    System.out.println(e.getMessage()); 
                } 
            }
            else
            {
            	sendIntent.putExtra("sms_body", body); 
            	sendIntent.setType("vnd.android-dir/mms-sms");
            	startActivity(sendIntent);
            }
    	}
    };
    
    public void displayAlert(String title, String message)
    {
     new AlertDialog.Builder(this).setMessage(message)  
           .setTitle(title)  
           .setCancelable(false)  
           .setNeutralButton(getString(R.string.OK),  
              new DialogInterface.OnClickListener() {  
              public void onClick(DialogInterface dialog, int whichButton){
                  // do nothing
              }  
              })  
           .show(); 
    }

    private OnClickListener dislikeListener = new OnClickListener() {
    	public void onClick(View v) {
    		client.block();
    		displayAlert(getString(R.string.Dislike), getString(R.string.PeerDislike));
    	}
    };
    
    private OnClickListener facebookListener = new OnClickListener() {
    	public void onClick(View v) {
    		spinnerChannel.setSelection(1);	// set facebook channel
    	}
    };
    
    // Create an anonymous implementation of OnClickListener
    private OnTouchListener touchListener = new OnTouchListener() {
        public boolean onTouch(View v, MotionEvent event) 
        {
        	try
        	{
	        	if(event.getAction() == MotionEvent.ACTION_DOWN)
	        	{
	        		/*switch(operatorIndex)
	        		{
	        		case 1:
	        			//buttonTalk.setBackgroundColor(0xFFFFFF);
	        			buttonTalk.setTextColor(0x4C93D2);
	        			break;
	        		case 2:
	        			break;
	        		}*/
	        		// TODO: start recording
	        		System.err.println("start");
	        		long t1 = System.nanoTime(); 
	        		startRecording();
	        		long t2 = System.nanoTime();
	        		System.err.println("dt = " + String.valueOf(t2 - t1));
	        	}
	        	else if(event.getAction() == MotionEvent.ACTION_UP)
	        	{
	        		/*switch(operatorIndex)
	        		{
	        		case 1:
	        			//buttonTalk.setBackgroundColor(0x4C93D2);
	        			//buttonTalk.setTextColor(0xFFFFFF);
	        			break;
	        		case 2:
	        			break;
	        		}*/

	        		// TODO: stop recording
	        		stopRecording();
	        		// TODO: upload audio file
	        		client.sendAudioFile(recorder.getPath());
	        	}
        	}
        	catch(Exception ex)
        	{
        		ex.printStackTrace();
        	}
        	return false;
        }

        //private MediaRecorder recorder;

        // TODO: move?
        private void startRecording() throws IOException
        {
        	recorder.start();
        }
 
        
        // TODO: move?
        private void stopRecording() 
        {
    		try {
				recorder.stop();
			} catch (IOException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}
        }
    };
        
    /** Called when the activity is first created. */
    @Override
    public void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        /*MediaRecorder r = new MediaRecorder();
		long t1 = System.nanoTime(); 
	    r.setAudioSource(MediaRecorder.AudioSource.MIC);
	    r.setOutputFormat(MediaRecorder.OutputFormat.THREE_GPP);
	    r.setAudioEncoder(MediaRecorder.AudioEncoder.AMR_NB);
	    String path = getFileStreamPath("audio.3gp").getAbsolutePath();
	    r.setOutputFile(path);
		long t2 = System.nanoTime();
		System.err.println("dt_setup = " + String.valueOf(t2 - t1));
	    try {
			r.prepare();
		} catch (IllegalStateException e1) {
			// TODO Auto-generated catch block
			e1.printStackTrace();
		} catch (IOException e1) {
			// TODO Auto-generated catch block
			e1.printStackTrace();
		}
		long t3 = System.nanoTime();
		System.err.println("dt_prepare = " + String.valueOf(t3 - t2));
	    r.start();
		long t4 = System.nanoTime();
		System.err.println("dt_start = " + String.valueOf(t4 - t3));
try {
	Thread.sleep(1000);
} catch (InterruptedException e) {
	// TODO Auto-generated catch block
	e.printStackTrace();
}
r.stop();*/
        
        /*mPreview = new Preview(this);
        //mDraw = new DrawOnTop(this);
        mOverlaySurfaceView = new OverlaySurfaceView(this);
       
        mOverlayThread = mOverlaySurfaceView.getThread();
      
        setContentView(mOverlaySurfaceView);
        addContentView(mPreview, new LayoutParams(LayoutParams.FILL_PARENT, LayoutParams.FILL_PARENT));

        mOverlaySurfaceView.bringToFront(); // commenting this makes the camera //preview to disapear and only the oierlay to be shown wihtout teh color //backgroudn indicating that the thread is working
  //on the otehr hand when it is uncommented as it is now, teh camera preview is //shown but the transparent red backgroudn og teh OverlaySurfaceView is seen //(meaing that the thread is not running
   */
        //savedContext = this;
        //surface = (SurfaceView)findViewById(R.id.surfaceView1);
        
        switch(operatorIndex)
        {
        case 0: 
        	setContentView(R.layout.main);
        	break;
        case 1:
        	setContentView(R.layout.main_op1);
        	break;
        case 2:
        	setContentView(R.layout.main_op2);
        	break;
        case 3:
        	setContentView(R.layout.main_op3);
        	break;
        case 4:
        	setContentView(R.layout.main_op4);
        	break;
        case 5:
        	setContentView(R.layout.main_op5);
        	break;
        }
        
        photoFilter = getString(R.string.ALL);
        
        initFacebook();
        
        // Listen to channel changes
        languageFilter = (CheckBox)findViewById(R.id.CheckBox01);
        languageFilter.setOnCheckedChangeListener(setOnCheckedChangeListener);
        
        spinnerChannel = (Spinner)findViewById(R.id.Spinner01);
        spinnerChannel.setOnItemSelectedListener(setOnItemSelectedListener);
        
        textStatus = (TextView)findViewById(R.id.TextView01);
        buttonInvite = (Button)findViewById(R.id.ButtonInvite);
        buttonInvite.setOnClickListener(inviteListener);
        
        buttonDislike = (Button)findViewById(R.id.ButtonDislike);
        buttonRepeat = (Button)findViewById(R.id.ButtonRepeat);
        buttonPhoto = (Button)findViewById(R.id.ButtonPhoto);
        if(operatorIndex != -1)
        {
        	buttonDislike.setOnClickListener(dislikeListener);
        	buttonRepeat.setOnClickListener(repeatListener);
    		if(getPackageManager().hasSystemFeature(PackageManager.FEATURE_CAMERA))
    		{
    			buttonPhoto.setOnClickListener(photoListener);
    		}
    		else
    		{
    			buttonPhoto.setVisibility(View.INVISIBLE);
    		}
        }
        else
        {
        	buttonDislike.setEnabled(false);
        	buttonRepeat.setEnabled(false);
        	buttonPhoto.setEnabled(false);
        }
        textRange = (TextView)findViewById(R.id.TextView03);
        textRange.setText(getString(R.string.RangeINF));
        
        Button buttonFacebook = (Button)findViewById(R.id.ButtonFacebook);
        buttonFacebook.setOnClickListener(facebookListener);
        
        /* Make the system know we want to control the volume on the MUSIC-STREAM with the Hardware-Buttons. */ 
        this.setVolumeControlStream(AudioManager.STREAM_MUSIC);        
        
        //recorder = new AudioRecorder("/skreeky_temp", this);// BUGFIX: getApplicationContext());
        recorder = new AudioRecorder2(this);
        
        // Capture our button from layout
        buttonTalk = (Button)findViewById(R.id.Button01);
        // Register the onClick listener with the implementation above
        buttonTalk.setOnClickListener(mCorkyListener);
        buttonTalk.setOnTouchListener(touchListener);
        
        SeekBar seekBar = (SeekBar)findViewById(R.id.SeekBar02);
        seekBar.setOnSeekBarChangeListener(seekBarListener);
        
        iconConnectedOn = (ImageView)findViewById(R.id.ImageView03);
        iconConnectedOff = (ImageView)findViewById(R.id.ImageView04);
        iconGpsOn = (ImageView)findViewById(R.id.ImageView05);
        iconGpsOff = (ImageView)findViewById(R.id.ImageView06);
        gpsFix = false;

        TelephonyManager phone = (TelephonyManager)getSystemService(Context.TELEPHONY_SERVICE);
        String deviceId = phone.getDeviceId();
        String languageId = Locale.getDefault().getLanguage();
        
        client = new SpotComClient("skreeky.com", 443, deviceId, languageId, this);
        client.setLanguageFilter(languageFilter.isChecked());
        client.setSliderValue(seekBar.getProgress());
        //client.start();
        
        //timer = new Timer();
        lm = (LocationManager)getSystemService(Context.LOCATION_SERVICE);
        
        loadSettings();
        
        recorder.initialize();
    }
    
    private void startUITimer() {
    	timer = new Timer();
        timer.schedule(new TimerTask() { 
            @Override 
            public void run() {
            	handler.post(updateUI);
            }
        }, 0, 5000 /* ms */);
    }
    
    private void stopUITimer() {
    	timer.cancel();
    }
    
    public void onPause()
    {
    	super.onPause();
    }
    
    public void onStop()
    {
    	super.onStop();
    	//recorder.uninitialize();
    	stopUITimer();
    	lm.removeGpsStatusListener(this);
    	lm.removeUpdates(this);
    	client.quit();
    	saveSettings();
    	/*if(camera != null)
    	{
    		camera.release();
    	}*/
    }
    
    public void onStart()
    {
    	super.onStart();
    	//recorder.initialize();
    	client.restart();
    	lm.addGpsStatusListener(this);
        lm.requestLocationUpdates(LocationManager.GPS_PROVIDER, 0, 0 /* 10.0f meters */, this);
        // TODO: put back? lm.requestLocationUpdates(LocationManager.NETWORK_PROVIDER, 0, 0, this);
        startUITimer();

		/*try
		{
    		camera = Camera.open();
    		if(camera != null)
    		{
    			Camera.Parameters parameters = camera.getParameters();
    			parameters.setPictureFormat(ImageFormat.JPEG); 
    			parameters.setPictureSize(320, 240);
    			camera.setParameters(parameters);
    			//camera.takePicture(null, null, jpegCallback); 
    		
    			//camera.release();
    		}
    		else
    		{
            	//displayAlert("Photo Error", "No mobile camera found.");
    		}
		}
		catch (Exception ex)
		{
			camera = null;
        	displayAlert("Photo Error", "Failed to access phone camera.");
		}*/
    }
    
    public void onResume()
    {
    	super.onResume();
    	//handler.post(updateUI);
    }
    
/*    public void talkPressed()
    {
    }
    
    public void onClick (View v) 
    {
    }*/
    
    /* Creates the menu items */
    public boolean onCreateOptionsMenu(Menu menu) {    
    	menu.add(0, MENU_QUIT, 0, getString(R.string.Quit));
    	menu.add(1, MENU_ABOUT, 1, getString(R.string.About));
    	return true;
  	}
    
    /* Handles item selections */
    public boolean onOptionsItemSelected(MenuItem item) {    
    	switch (item.getItemId()) {    
    		case MENU_QUIT:     
    			client.quit();
    			this.finish();        
    			return true;
    		case MENU_ABOUT:
				Intent i = new Intent(Intent.ACTION_VIEW); 
				Uri u = Uri.parse("http://accelerande.com/about.html"); 
				i.setData(u); 
				startActivity(i); 
    			return true;
    	}    
    	return false;
    }
    
    protected void onDestroy()
    {
    	super.onDestroy();
    	timer.cancel();
    	recorder.uninitialize();
    }
   
    private OnCheckedChangeListener setOnCheckedChangeListener = new OnCheckedChangeListener() { 
		public void onCheckedChanged(CompoundButton buttonView, boolean isChecked) {
			// Pass language filter flag to client class
			client.setLanguageFilter(languageFilter.isChecked());
    		client.sendInfo();
		}
    };
    
    private OnItemSelectedListener setOnItemSelectedListener = new OnItemSelectedListener() {
		public void onItemSelected(AdapterView<?> arg0, View arg1, int arg2, long arg3) {
			
			if(isFacebookChannelActive() && !hasFacebookInfo())
			{
				connectToFacebook();
			}
    		client.setChannel(((String)spinnerChannel.getSelectedItem()).split(" ")[0]);
    		
    		if(client.getChannel().contains("-"))
    		{
    			languageFilter.setChecked(false);
    		}
    		else
    		{
    			client.sendInfo();
    		}
		}

		public void onNothingSelected(AdapterView<?> arg0) 
		{
		}	
    };
/*    
    private DialogListener loginDialogListener = new DialogListener() {

		public void onCancel() {
			// TODO Auto-generated method stub
			
		}

		public void onComplete(Bundle values) {
			new Thread() {
				  @Override public void run() {
		    			try {
							String me = facebook.request("me");
							String friends = facebook.request("me/friends");
							JSONObject json = Util.parseJson(me);
			                facebookID = json.getString("id");
			                json = Util.parseJson(friends);
			                JSONArray jsonFriends = json.getJSONArray("friends");
			                facebookFriendIDs = new String[jsonFriends.length()];
							for(int n = 0; n < jsonFriends.length(); n++) {
									JSONObject friend = jsonFriends.getJSONObject(n);
									facebookFriendIDs[n] = friend.getString("id");
							}
						} catch (MalformedURLException e) {
							// TODO Auto-generated catch block
							e.printStackTrace();
						} catch (IOException e) {
							// TODO Auto-generated catch block
							e.printStackTrace();
						} catch (JSONException e) {
							// TODO Auto-generated catch block
							e.printStackTrace();
						} catch (FacebookError e) {
							// TODO Auto-generated catch block
							e.printStackTrace();
						}
				  }
				}.start();
		}

		public void onError(DialogError e) {
			// TODO Auto-generated method stub
			
		}

		public void onFacebookError(FacebookError e) {
			// TODO Auto-generated method stub
			
		}
    	
    };
*/
    
    private void clearFacebookInfo()
    {
    	facebookID = "";
    	facebookFriendIDs = null;
    }
    
    private boolean isFacebookChannelActive()
    {
    	String channel = (String)spinnerChannel.getSelectedItem();
    	return channel.equals("Facebook");
    }
    
    private boolean hasFacebookInfo()
    {
    	return !facebookID.equals("");
    }
    
    private void connectToFacebook() {
		try
		{
			if(!connectingToFacebook)
			{
				connectingToFacebook = true;
				facebook.authorize(spinnerChannel.getContext(), APP_ID, PERMISSIONS, new LoginDialogListener());
			}
		}
		catch(Exception ex)
		{
		}
    }
    
    public void onLocationChanged(Location location) {
    	gpsFix = true;
    	client.setLocation(location.getLatitude(), location.getLongitude());
    }

	public void onGpsStatusChanged(int event) {
		switch(event) {
		case GpsStatus.GPS_EVENT_FIRST_FIX:
			gpsFix = true;
			break;
		case GpsStatus.GPS_EVENT_STOPPED:
			gpsFix = false;
			break;
		}
	}

	public void onProviderDisabled(String provider) {
	}

	public void onProviderEnabled(String provider) {
	}

	public void onStatusChanged(String provider, int status, Bundle extras) {
	}

    private SeekBar.OnSeekBarChangeListener seekBarListener = new SeekBar.OnSeekBarChangeListener() {
    	public void onProgressChanged(SeekBar seekBar, int progress, boolean fromUser) {
    		client.setSliderValue(progress);
    		String radius = client.getRadiusAsString();
    		if(radius.equals("INF"))
    		{
    			strRange = getString(R.string.RangeINF);
    		}
    		else
    		{
    			strRange = getString(R.string.RangeNS, client.getRadiusAsString());
    		}
    		SkreekyMain.this.runOnUiThread(new Runnable() {
                public void run() {
            		textRange.setText(strRange);
                }
            });
		}
    	
    	public void onStartTrackingTouch(SeekBar seekBar) {
    	}
    	
    	public void onStopTrackingTouch(SeekBar seekBar) {
    	}
    };
    
    public class SampleRequestListener extends BaseRequestListener {

        public void onComplete(final String response) {
            try {
                // process the response here: executed in background thread
                Log.d("Facebook-Example", "Response: " + response.toString());
                JSONObject json = Util.parseJson(response);

                // Get facebook ID and friends IDs
                clearFacebookInfo();
                String id = json.getString("id");
				String friends = facebook.request("me/friends");
                json = Util.parseJson(friends);
                JSONArray jsonFriends = json.getJSONArray("data");
                facebookFriendIDs = new String[jsonFriends.length()];
				for(int n = 0; n < jsonFriends.length(); n++) {
					JSONObject friend = jsonFriends.getJSONObject(n);
					facebookFriendIDs[n] = friend.getString("id");
				}		
				facebookID = id;
				client.setFacebookInfo(facebookID, facebookFriendIDs);

                // then post the processed result back to the UI thread
                // if we do not do this, an runtime exception will be generated
                // e.g. "CalledFromWrongThreadException: Only the original 
                // thread that created a view hierarchy can touch its views."
                /*SkreekyMain.this.runOnUiThread(new Runnable() {
                    public void run() {
                        //mText.setText("Hello there, " + name + "!");
                    }
                });*/
            } catch (JSONException e) {
                Log.w("Facebook-Example", "JSON Error in response");
            } catch (FacebookError e) {
                Log.w("Facebook-Example", "Facebook Error: " + e.getMessage());
            } catch (MalformedURLException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			} catch (IOException e) {
				// TODO Auto-generated catch block
				e.printStackTrace();
			}
        	connectingToFacebook = false;
        }
    }

    public class SampleAuthListener implements SessionEvents.AuthListener {
        
        public void onAuthSucceed() {
        	// TODO:
            //mText.setText("You have logged in! ");
            //mRequestButton.setVisibility(View.VISIBLE);
            //mPostButton.setVisibility(View.VISIBLE);
        }

        public void onAuthFail(String error) {
            // TODO:
        	//mText.setText("Login Failed: " + error);
        	runOnUiThread(new Runnable()
        	{
        		public void run()
        		{
        			// Go back to ALL channel
        			spinnerChannel.setSelection(0);
        			
        			// TODO: display popup (that auth failed)
        		}
        	});
        	connectingToFacebook = false;
        }
    }

    public class SampleLogoutListener implements SessionEvents.LogoutListener {
        public void onLogoutBegin() {
            // TODO: mText.setText("Logging out...");
        }
        
        public void onLogoutFinish() {
        	// TODO: mText.setText("You have logged out! ");
            //mRequestButton.setVisibility(View.INVISIBLE);
            //mPostButton.setVisibility(View.INVISIBLE);
        }
    }

    private final class LoginDialogListener implements DialogListener {
        public void onComplete(Bundle values) {
            SessionEvents.onLoginSuccess();
            // Start to request my facebook ID
            fbAsyncRunner.request("me", new SampleRequestListener());
        }

        public void onFacebookError(FacebookError error) {
            SessionEvents.onLoginError(error.getMessage());
        }
        
        public void onError(DialogError error) {
            SessionEvents.onLoginError(error.getMessage());
        }

        public void onCancel() {
            SessionEvents.onLoginError("Action Canceled");
        }
    }

    private void initFacebook()
    {
        facebook = new Facebook();
        fbAsyncRunner = new AsyncFacebookRunner(facebook);
        SessionStore.restore(facebook, this);
        SessionEvents.addAuthListener(new SampleAuthListener());
        SessionEvents.addLogoutListener(new SampleLogoutListener());
    }
    
    private void saveSettings()
    {
    	try
    	{
    		Settings settings = new Settings();
    		settings.setChannel(spinnerChannel.getSelectedItemPosition());
    		settings.setFilter(client.getFilter());
    		settings.setUserId(client.getUserId());
    		settings.setLatitude(client.getLatitude());
    		settings.setLongitude(client.getLongitude());
    		FileOutputStream fos = openFileOutput("settings", Context.MODE_PRIVATE);
    		ObjectOutputStream out = new ObjectOutputStream(fos);
    		out.writeObject(settings);
    		out.close();
    		//fos.close();    	
    	}
    	catch(IOException ex)
    	{
    		//System.err.println(ex.getMessage());
    	}
    }
    
    private void loadSettings()
    {
    	try
    	{
    		FileInputStream fis = openFileInput("settings");
    		ObjectInputStream in = new ObjectInputStream(fis);
    		Settings settings = (Settings)in.readObject();
    		spinnerChannel.setSelection(settings.getChannel());
    		photoFilter = settings.getFilter();
    		photoUserId = settings.getUserId();
    		photoLatitude = settings.getLatitude();
    		photoLongitude = settings.getLongitude();
    		in.close();
    	}
    	catch(Exception ex)
    	{
    	}
    }
    
    private String popupText;
    public void displayPopup(String text)
    {
    	popupText = new String(text);
    	runOnUiThread(new Runnable() {
            public void run() {
            	new AlertDialog.Builder(spinnerChannel.getContext()).setMessage(popupText).setPositiveButton(getString(R.string.OK), null).show();   
            }
    	});
    }
}
