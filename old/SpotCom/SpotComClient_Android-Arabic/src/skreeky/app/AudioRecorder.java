package skreeky.app;

//import java.io.File;
import java.io.IOException;

import android.content.Context;
import android.media.MediaRecorder;
//import android.os.Environment;

/**
 * @author <a href="http://www.benmccann.com">Ben McCann</a>
 */
public class AudioRecorder {

  final MediaRecorder recorder = new MediaRecorder();
  final String path;

  /**
   * Creates a new audio recording at the given path (relative to root of SD card).
   */
  public AudioRecorder(String path, Context context) {
	  String path2 = context.getFileStreamPath("audio.3gp").getAbsolutePath();
    this.path = path2;//getPath(context, "audio.3gp");//sanitizePath(path);
  }

/*  private String getPath(Context context, String filename) {
	  try {
		  String path = context.getFileStreamPath("foo").getParentFile().getAbsolutePath();
		  String fullFilename = path + "/" + filename;
		  return fullFilename;
	  } catch (Exception ex) {
	  }
	  return null;
  }*/

/*  private String sanitizePath(String path) {
    if (!path.startsWith("/")) {
      path = "/" + path;
    }
    if (!path.contains(".")) {
      path += ".3gp";
    }
    return Environment.getDataDirectory().getAbsolutePath() + path;
  }*/

  /**
   * Starts a new recording.
   */
  public void start() throws IOException {
    /*String state = android.os.Environment.getExternalStorageState();
    if(!state.equals(android.os.Environment.MEDIA_MOUNTED))  {
        throw new IOException("SD Card is not mounted.  It is " + state + ".");
    }*/
/*
    // make sure the directory we plan to store the recording in exists
    File directory = new File(path).getParentFile();
    if (!directory.exists() && !directory.mkdirs()) {
      throw new IOException("Path to file could not be created.");
    }
    
    File f = new File(path);
    if(!f.exists())
    {
    	f.createNewFile();
    }
*/
		long t1 = System.nanoTime(); 
    recorder.setAudioSource(MediaRecorder.AudioSource.MIC);
    recorder.setOutputFormat(MediaRecorder.OutputFormat.THREE_GPP);
    recorder.setAudioEncoder(MediaRecorder.AudioEncoder.AMR_NB);
    recorder.setOutputFile(path);
	long t2 = System.nanoTime();
	System.err.println("dt_setup = " + String.valueOf(t2 - t1));
    recorder.prepare();
	long t3 = System.nanoTime();
	System.err.println("dt_prepare = " + String.valueOf(t3 - t2));
    recorder.start();
	long t4 = System.nanoTime();
	System.err.println("dt_start = " + String.valueOf(t4 - t3));
  }

  /**
   * Stops a recording that has been previously started.
   */
  public void stop() throws IOException {
    recorder.stop();
    // BUGFIX: recorder.reset();
    //recorder.release();
  }
  
  public String getPath()
  {
	  return new String(path);
  }

}
