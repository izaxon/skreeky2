package skreeky.app;

import java.util.TimerTask;
import skreeky.app.SpotComClient;

public class InfoTimerClass extends TimerTask {

	private SpotComClient client;
	public InfoTimerClass(SpotComClient client)
	{
		this.client = client;
	}
	
	public void run()
	{
		client.sendInfo();
	}
}
