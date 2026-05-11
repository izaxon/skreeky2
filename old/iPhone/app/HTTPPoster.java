package skreeky.app;

import java.io.IOException; 
import java.util.ArrayList; 
import java.util.Iterator; 
import java.util.List; 
import java.util.Map; 

import org.apache.http.HttpResponse; 
import org.apache.http.NameValuePair; 
import org.apache.http.client.ClientProtocolException; 
import org.apache.http.client.HttpClient; 
import org.apache.http.client.entity.UrlEncodedFormEntity; 
import org.apache.http.client.methods.HttpPost; 
//import org.apache.http.entity.StringEntity;
import org.apache.http.impl.client.DefaultHttpClient; 
import org.apache.http.message.BasicNameValuePair; 
//import org.apache.http.util.EntityUtils;
/** 
 * A refactoring of the code provided by Moons on this page 
 * http://www.anddev.org/doing_http_post_with_the_current_sdk-t5911.html 
 * 
 * Allows to send POST requests to a configurable server 
 * 
 * @author Moons, Wadael 
 * 
 */ 
public class HTTPPoster { 

/*	public static HttpResponse doPost2(String url, Map<String, String> kvPairs, String data)
	{
		HttpClient client = new DefaultHttpClient();  
		HttpPost post = new HttpPost(url);  
		FileBody bin = new FileBody(file);  
		StringBody media_entity_part = new StringBody(media_entity);  
		MultipartEntity reqEntity = new MultipartEntity();  
		reqEntity.addPart("bin", bin);  
		reqEntity.addPart("media_entity", media_entity_part);  
		post.setEntity(reqEntity);  
		HttpResponse response = client.execute(post);  
		HttpEntity resEntity = response.getEntity();  
		if (resEntity != null) {      
			resEntity.consumeContent();  
		}	
	}
*/
	
	// TODO: use http://books.google.com/books?id=HQ1mG3FIEgoC&pg=PA267&lpg=PA267&dq=multipart+post+android&source=bl&ots=46LC0-NqMX&sig=8VolxZWL_ttzsj0m4mdGQWrGztQ&hl=en&ei=dB6MS8G6BcGG-Qa2suTjDQ&sa=X&oi=book_result&ct=result&resnum=10&ved=0CCwQ6AEwCQ#v=onepage&q=multipart%20post%20android&f=false
	// to get http POST to work with data (xml string)!?!?
    public static HttpResponse doPost(String url, Map<String, String> kvPairs) 
               throws ClientProtocolException, IOException { 
          HttpClient httpclient = new DefaultHttpClient(); 
          HttpPost httppost = new HttpPost(url); 

          if (kvPairs != null && kvPairs.isEmpty() == false) { 
               List<NameValuePair> nameValuePairs = new ArrayList<NameValuePair>( 
                         kvPairs.size()); 
               String k, v; 
               Iterator<String> itKeys = kvPairs.keySet().iterator(); 
               while (itKeys.hasNext()) { 
                    k = itKeys.next(); 
                    v = kvPairs.get(k); 
                    nameValuePairs.add(new BasicNameValuePair(k, v)); 
               } 
               httppost.setEntity(new UrlEncodedFormEntity(nameValuePairs)); 
          } 
          
          //StringEntity stringEntity = new StringEntity(data);
          //httppost.setEntity(stringEntity);
          

          HttpResponse response; 
          response = httpclient.execute(httppost);
          // TODO: how to get response text?
          //String ret = EntityUtils.toString(response.getEntity());
          return response; 
     } 
} 