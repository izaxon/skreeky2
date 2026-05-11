package skreeky.app;

import java.io.Serializable;

public class Settings implements Serializable {
	private static final long serialVersionUID = 1;
	private int channel = 0;
	private String filter = "";
	private String userId = "";
	private double latitude = 0;
	private double longitude = 0;

	public void setChannel(int channel) {
		this.channel = channel;
	}
	public int getChannel() {
		return channel;
	}
	
	public void setFilter(String filter)
	{
		this.filter = new String(filter);
	}
	
	public String getFilter()
	{
		return new String(this.filter);
	}
	
	public void setUserId(String userId)
	{
		this.userId = new String(userId);
	}
	
	public String getUserId()
	{
		return new String(userId);
	}
	
	public void setLatitude(double latitude)
	{
		this.latitude = latitude;
	}

	public double getLatitude()
	{
		return latitude;
	}

	public void setLongitude(double longitude)
	{
		this.longitude = longitude;
	}
	
	public double getLongitude()
	{
		return longitude;
	}
}
