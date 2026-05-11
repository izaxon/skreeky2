//
//  SpotComViewController.m
//  SpotCom
//
//  Created by Johan Isaksson on 2009-08-07.
//  Copyright Izaxon AB 2009-2010. All rights reserved.
//

#import "SpotComViewController.h"
//#include "AudioToolbox/AudioServices.h"
#include "Base64.h"
#define USE_NEW_AUDIO
#ifdef USE_NEW_AUDIO
#include "AudioPlayer.h"
#else
#include "AudioUrlPlayer.h"
#endif
#ifdef DEBUG_SKREEKY
#define CHANNEL_TEXT_CHARACTERS	@"ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-abcdefghijklmnopqrstuvwxyz" 
#else
#define CHANNEL_TEXT_CHARACTERS	@"ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-abcdefghijklmnopqrstuvwxyz" 
#endif
#define kFeatureTextChannel @"com.izaxon.skreeky.text_channel"
#define kFeaturePhoto @"com.izaxon.skreeky.photo"

@implementation SpotComViewController
@synthesize connectedPeers;
@synthesize connectedUsers;
@synthesize switchConnected;
@synthesize switchGPS;
@synthesize recorder;
@synthesize slider;
@synthesize channel;
@synthesize timer;
@synthesize buttonTalk;
@synthesize webBrowser;
@synthesize labelRange;
@synthesize audioLimitTimer;
@synthesize switchLanguageFilter;
@synthesize gpsOn;
@synthesize gpsOff;
@synthesize connectedOn;
@synthesize connectedOff;
@synthesize labelAnyChannel;
@synthesize textAnyChannel;
@synthesize buttonInfo;
@synthesize textAnyChannelTemp;
@synthesize buttonBuyNow;
@synthesize buttonInvite;
@synthesize buttonFacebook;
@synthesize buttonDislike;
@synthesize buttonReplay;
@synthesize photoView;
@synthesize photoCloseButton;
@synthesize photoButton;
@synthesize adView;
@synthesize bannerIsVisible;

//static void MyAudioServicesSystemSoundCompletionProc(SystemSoundID ssID, void *clientData);

// New handling of range slider
int ranges[] =     // TODO: move to SpotComClient class?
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

- (void)initAdView
{
	//ADBannerView *adView = [[ADBannerView alloc] initWithFrame:CGRectZero];
	//adView.currentContentSizeIdentifier = ADBannerContentSizeIdentifier320x50;
	//[self.view addSubview:adView];
	//[webBrowser setHidden:TRUE];
	//[adView setHidden:FALSE];
}

- (BOOL)bannerViewActionShouldBegin:(ADBannerView *)banner willLeaveApplication:(BOOL)willLeave
{
/*    NSLog(@"Banner view is beginning an ad action");
    BOOL shouldExecuteAction = [self allowActionToRun]; // your application implements this method
    if (!willLeave && shouldExecuteAction)
    {
        // insert code here to suspend any services that might conflict with the advertisement
    }
    return shouldExecuteAction;*/
	return YES;
}

- (void)bannerViewDidLoadAd:(ADBannerView *)banner
{
/*    if (!self.bannerIsVisible)
    {
        [UIView beginAnimations:@"animateAdBannerOn" context:NULL];
		// assumes the banner view is offset 50 pixels so that it is not visible.
        banner.frame = CGRectOffset(banner.frame, 0, 50);
        [UIView commitAnimations];
        self.bannerIsVisible = YES;
    }*/
	if (!self.bannerIsVisible)
	{
		[UIView beginAnimations:@"animateAdBannerOn" context:NULL];
		banner.frame = CGRectOffset(banner.frame, 0, -50);
		[UIView commitAnimations];
		self.bannerIsVisible = YES;
		[webBrowser setHidden:YES];
	}
//	[webBrowser setHidden:YES];
//	[adView setHidden:NO];
}

- (void)bannerView:(ADBannerView *)banner didFailToReceiveAdWithError:(NSError *)error
{
/*	if (self.bannerIsVisible)
    {
        [UIView beginAnimations:@"animateAdBannerOff" context:NULL];
		// assumes the banner view is at the top of the screen.
        banner.frame = CGRectOffset(banner.frame, 0, -50);
        [UIView commitAnimations];
        self.bannerIsVisible = NO;
    }*/
	
	if (self.bannerIsVisible)
	{
		[UIView beginAnimations:@"animateAdBannerOff" context:NULL];
		banner.frame = CGRectOffset(banner.frame, 0, 50);
		[UIView commitAnimations];
		self.bannerIsVisible = NO;
		[webBrowser setHidden:NO];
	}
	
	//[webBrowser setHidden:NO];
	//[adView setHidden:YES];
}

-(void) viewDidLoad
{
	self.bannerIsVisible = NO;
	//[adView setHidden:YES];
	[super viewDidLoad];
}

- (void)initVariables
{
//#ifdef DEBUG_SKREEKY
//	SERVER_ADDRESS = [[NSMutableString alloc] initWithString:@"skreeky.net"];	
//	SERVICE_URL = [[NSMutableString alloc] initWithString:@"http://skreeky.net/SpotComWS/Service1.asmx"];	
//#else
	SERVER_ADDRESS = [[NSMutableString alloc] initWithString:@"skreeky.com"];	// RELEASE_TODO
	SERVICE_URL = [[NSMutableString alloc] initWithString:@"http://skreeky.com/SpotComWS/Service1.asmx"];	// RELEASE_TODO
//#endif
	SERVER_PORT = 443;	// RELEASE_TODO
	USER_ID = [[NSMutableString alloc] initWithString:@""];
	httpSender = [[SendHttpRequest alloc] init];
	
	// Get language (en, sv, ...)
	NSUserDefaults* defs = [NSUserDefaults standardUserDefaults];
	NSArray* languages = [defs objectForKey:@"AppleLanguages"];
	language = [languages objectAtIndex:0];
	
	// Get device ID
	deviceID = [[NSString alloc] initWithString:[[UIDevice currentDevice] uniqueIdentifier]];

	// TODO: show or hide!
//	[self hideTextChannelFeature];
	[self turnOffTextChannelFeature];
	
	fbSession = NULL;
	facebookID = NULL;
	facebookFriendIDs = NULL;
	connectingToFacebook = false;
	bFacebookSent = false;
	
	lastAudioUrl = NULL;	
}

- (void)connect
{
	[self connect:SERVER_ADDRESS];
}

/*
// The designated initializer. Override to perform setup that is required before the view is loaded.
- (id)initWithNibName:(NSString *)nibNameOrNil bundle:(NSBundle *)nibBundleOrNil {
    if (self = [super initWithNibName:nibNameOrNil bundle:nibBundleOrNil]) {
        // Custom initialization
    }
    return self;
}
*/

/*
// Implement loadView to create a view hierarchy programmatically, without using a nib.
- (void)loadView {
}
*/


/*
// Implement viewDidLoad to do additional setup after loading the view, typically from a nib.
- (void)viewDidLoad {
    [super viewDidLoad];
}
*/


/*
// Override to allow orientations other than the default portrait orientation.
- (BOOL)shouldAutorotateToInterfaceOrientation:(UIInterfaceOrientation)interfaceOrientation {
    // Return YES for supported orientations
    return (interfaceOrientation == UIInterfaceOrientationPortrait);
}
*/

void interruptionListener(	void *	inClientData,
						  UInt32	inInterruptionState)
{
}

void propListener(	void *                  inClientData,
				  AudioSessionPropertyID	inID,
				  UInt32                  inDataSize,
				  const void *            inData)
{
}

- (void)didReceiveMemoryWarning {
	// Releases the view if it doesn't have a superview.
    [super didReceiveMemoryWarning];
	
	// Release any cached data, images, etc that aren't in use.
}

- (void)viewDidUnload {
	// Release any retained subviews of the main view.
	// e.g. self.myOutlet = nil;
}


- (void)dealloc {
	[self resetFacebook];
/*	if(fbSession != NULL)
	{
		[fbSession.delegates removeObject:self];
		[fbSession release];
		fbSession = NULL;
	}*/
	
	//adView.delegate = nil;
	//[adView release];

    [super dealloc];
}


- (IBAction)talk:(id)sender {
	talkButtonDown = TRUE;
	recordedFile = [[NSString alloc] initWithString:@"record.wav"];
	audioLimitTimer = [NSTimer scheduledTimerWithTimeInterval:10.0 target:self selector:@selector(timerAudioLimitReached:) userInfo:nil repeats:NO]; 
	recorder->StartRecord((CFStringRef)recordedFile);
	[recordedFile retain];	// TODO: can we avoid this? property=>synthesize?
}


- (IBAction)stop:(id)sender {
	if(talkButtonDown)
	{
	talkButtonDown = FALSE;
	[audioLimitTimer invalidate];
	recorder->StopRecord();	

	NSString* filename = [NSTemporaryDirectory() stringByAppendingPathComponent: @"record.wav"];
	
	// Replay sound... TODO: remove
	/*
	SystemSoundID audio;
	AudioServicesCreateSystemSoundID((CFURLRef)[NSURL fileURLWithPath:recordedFile], &audio);
	AudioServicesPlaySystemSound(audio);  	
	*/
	
		// TODO: switch to printf alike command for building the xml request
		// TODO: call new Upload function (which takes more parameters)
		
	// Upload sound
	NSString* requestXml = [[NSString alloc] initWithString:@"<?xml version=\"1.0\" encoding=\"utf-8\"?><soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\"><soap12:Body><Upload xmlns=\"http://skreeky.com\"><username>USERNAME</username><latitude>LATITUDE</latitude><longitude>LONGITUDE</longitude><audioFile>AUDIO_FILE</audioFile><filter>FILTER</filter></Upload></soap12:Body></soap12:Envelope>"];
	NSFileManager *fm = [NSFileManager alloc];
	NSData* data = [fm contentsAtPath:filename];
	//NSString* logText = [[NSString alloc] initWithFormat:@"audio of length %d sent", [data length]];
	//NSLog(logText);
	NSString* audioFileData = [Base64 encode:(const uint8_t*)[data bytes] length:[data length]];
	NSString* xml = [requestXml stringByReplacingOccurrencesOfString:@"AUDIO_FILE" withString:audioFileData];
	NSString* filter = [[NSString alloc] initWithString:channelFilter];
	NSString* xml2 = [xml stringByReplacingOccurrencesOfString:@"FILTER" withString:filter];
	NSString* xml3 = [xml2 stringByReplacingOccurrencesOfString:@"USERNAME" withString:USER_ID];
	NSString* xml4 = [xml3 stringByReplacingOccurrencesOfString:@"LATITUDE" withString:[[NSString alloc] initWithFormat:@"%f", latitude]];
	NSString* xml5 = [xml4 stringByReplacingOccurrencesOfString:@"LONGITUDE" withString:[[NSString alloc] initWithFormat:@"%f", longitude]];
	[self sendHttpRequest:SERVICE_URL:xml5];
	}
}

- (void)initAudio
{
	OSStatus error = AudioSessionInitialize(NULL, NULL, interruptionListener, self);
	//if (error) printf("ERROR INITIALIZING AUDIO SESSION! %d\n", error);
	//else
	if(!error)
	{										
		error = AudioSessionAddPropertyListener(kAudioSessionProperty_AudioRouteChange, propListener, self);
		//if (error) printf("ERROR ADDING AUDIO SESSION PROP LISTENER! %d\n", error);
		if(!error) 
		{
			UInt32 inputAvailable = 0;
			UInt32 size = sizeof(inputAvailable);
		
			// we do not want to allow recording if input is not available
			error = AudioSessionGetProperty(kAudioSessionProperty_AudioInputAvailable, &size, &inputAvailable);
			//if (error) printf("ERROR GETTING INPUT AVAILABILITY! %d\n", error);
			if(!error)
			{
				// TODO:		btn_record.enabled = (inputAvailable) ? YES : NO;
				// we also need to listen to see if input availability changes
				error = AudioSessionAddPropertyListener(kAudioSessionProperty_AudioInputAvailable, propListener, self);
				//if (error) printf("ERROR ADDING AUDIO SESSION PROP LISTENER! %d\n", error);
			}
		}
	}
}

- (void)loadSettings
{
	NSUserDefaults *prefs = [NSUserDefaults standardUserDefaults];
	latitude = [prefs doubleForKey:@"latitude"];	
	longitude = [prefs doubleForKey:@"longitude"];  
	slider.value = [prefs floatForKey:@"range"];
	[self radiusValueChanged:self];
	[channel setSelectedSegmentIndex:[prefs integerForKey:@"channel"]];
	[self channelChanged:self];
	[textAnyChannel setText:[prefs stringForKey:@"text_channel"]];
	featureTextChannel = [prefs boolForKey:@"feature_text_channel"];
	if(featureTextChannel)	// TODO: move to other location?
	{
		[self turnOnTextChannelFeature];
	}
	else
	{
		[textAnyChannel setText:@"- not installed -"];
	}
	featurePhoto = [prefs boolForKey:@"feature_photo"];
	[switchLanguageFilter setOn:![prefs boolForKey:@"language_filter"]];
}

- (void)saveSettings
{
	NSUserDefaults *prefs = [NSUserDefaults standardUserDefaults];
	if(latitude != 0.0 && longitude != 0.0)
	{
		[prefs setDouble:latitude forKey:@"latitude"];
		[prefs setDouble:longitude forKey:@"longitude"];
	}
	[prefs setFloat:slider.value forKey:@"range"];
	[prefs setInteger:[channel selectedSegmentIndex] forKey:@"channel"];
	[prefs setObject:[textAnyChannel text] forKey:@"text_channel"];
	[prefs setBool:featureTextChannel forKey:@"feature_text_channel"];
	[prefs setBool:![switchLanguageFilter isOn] forKey:@"language_filter"];
	[prefs setBool:featurePhoto forKey:@"feature_photo"];
	[prefs synchronize];
}

- (IBAction)connect:(NSString*)urlStr
{
	// Load settings
/* TODO: add
	NSUserDefaults *prefs = [NSUserDefaults standardUserDefaults];
	latitude = [prefs doubleForKey:@"latitude"];	// TODO: skip since it is better to have all new non-GPS signal users in one location?
	longitude = [prefs doubleForKey:@"longitude"];  // TODO: see above
	slider.value = [prefs floatForKey:@"range"];
	[self radiusValueChanged:self];
	[channel setSelectedSegmentIndex:[prefs integerForKey:@"channel"]];
	[self channelChanged:self];
 */
    [self loadSettings];
	
	// Reset bytes read counter
	bytesRead = 0;//[[NSNumber alloc] initWithInt:0];	// TODO: release...where?
	recorder = new AQRecorder(); 	// TODO: move to init...
	//latitude = 0;	// TODO: move to init...
	//longitude = 0;	// TODO: move
	channelFilter = [[NSMutableString alloc] initWithString:@"ALL"];
	[self updateChannelFilter];
	if([channel selectedSegmentIndex] == UISegmentedControlNoSegment)
	{
		[textAnyChannel setTextColor:[UIColor colorWithRed:0.2f green:0.4353f blue:0.8353f alpha:1.0f]];
		[textAnyChannel setFont:[UIFont boldSystemFontOfSize:17.0f]]; 
	}
	[buttonTalk setEnabled:FALSE];
	editingFilter = FALSE;
	[webBrowser loadRequest:[NSURLRequest requestWithURL:[NSURL URLWithString:@"http://skreeky.com/banner.htm"]]];	// RELEASE_TODO
	bHeloSent = FALSE;
		
	[self getStreamsToHostNamed:urlStr port:SERVER_PORT inputStream:&iStream outputStream:&oStream];
	
	[iStream retain];
	[oStream retain];
 	[iStream setDelegate:self];
 	[oStream setDelegate:self];
	[iStream scheduleInRunLoop:[NSRunLoop currentRunLoop] forMode:NSDefaultRunLoopMode];
	[oStream scheduleInRunLoop:[NSRunLoop currentRunLoop] forMode:NSDefaultRunLoopMode];
	[iStream open];
	[oStream open];
	
	timer = [NSTimer scheduledTimerWithTimeInterval:10.0 target:self selector:@selector(timerFireMethod:) userInfo:nil repeats:YES]; 
	[self timerFireMethod:timer];	// call timer immediately to send HELO asap
	
	[buttonReplay setEnabled:FALSE];
	[buttonDislike setEnabled:FALSE];
}

- (void)getStreamsToHostNamed:(NSString *)hostName 
						 port:(NSInteger)port 
				  inputStream:(NSInputStream **)inputStreamPtr 
				 outputStream:(NSOutputStream **)outputStreamPtr
{
    CFReadStreamRef     readStream;
    CFWriteStreamRef    writeStream;
	
    assert(hostName != nil);
    assert( (port > 0) && (port < 65536) );
    assert( (inputStreamPtr != NULL) || (outputStreamPtr != NULL) );
	
    readStream = NULL;
    writeStream = NULL;
	
    CFStreamCreatePairWithSocketToHost(
									   NULL, 
									   (CFStringRef) hostName, 
									   port, 
									   ((inputStreamPtr  != nil) ? &readStream : NULL),
									   ((outputStreamPtr != nil) ? &writeStream : NULL)
									   );
	
    if (inputStreamPtr != NULL) {
        *inputStreamPtr  = [NSMakeCollectable(readStream) autorelease];
    }
    if (outputStreamPtr != NULL) {
        *outputStreamPtr = [NSMakeCollectable(writeStream) autorelease];
    }
}

- (void)stream:(NSStream *)stream handleEvent:(NSStreamEvent)eventCode {
	
    switch(eventCode) {
		case NSStreamEventOpenCompleted:
			[switchConnected setOn:TRUE];
			[connectedOn setHidden:FALSE];
			[connectedOff setHidden:TRUE];
			break;
		case NSStreamEventErrorOccurred:
		case NSStreamEventEndEncountered:
			[switchConnected setOn:FALSE];
			[connectedOn setHidden:TRUE];
			[connectedOff setHidden:FALSE];
			break;
        case NSStreamEventHasBytesAvailable:
        {
            if(!_data) {
                _data = [[NSMutableData data] retain];
            }
            uint8_t buf[1024];
            unsigned int len = 0;
            len = [(NSInputStream *)stream read:buf maxLength:1024];
            if(len) {
                [_data appendBytes:(const void *)buf length:len];
                // TODO: remove comment...bytesRead is an instance variable of type NSNumber.
                bytesRead = bytesRead + len;
				
				//NSLog(@"Succeeded! Received %d bytes of data",[_data length]);
				NSString *aStr = [[NSString alloc] initWithData:_data encoding:NSASCIIStringEncoding];
				
				// TODO: use splitting of strings to separate commands properly below (is it necessary?)
				NSRange range = [aStr rangeOfString:@"\r\n"];
				if(range.location != NSNotFound)
				{
					NSArray *listItems = [aStr componentsSeparatedByString:@"\r\n"];
					for(int n = 0; n < [listItems count]/* - 1*/; n++)
					{
						NSString* str = [listItems objectAtIndex:n];
						[self process:str];	// process and handle command 
					}
				}
				
				[_data release];
				_data = 0;
            } else {
                NSLog(@"no buffer!");
			}
            break;
        }
	}
}

- (void)process:(NSString *)command {

	//NSLog(command);
	if([command rangeOfString:@"STAT: "].location != NSNotFound)
	{
//		AudioPlayer* player = [[AudioPlayer alloc] init];
//		[player playAudioFromUrl:@"http://skreeky.net/SpotComWS/files/0e609b46-b31a-4838-b0c5-104cf0446587_5765705_1196353_ALL_00051.wav"];

		int con1;
		int con2;
		int preferredRadius;
		int canTalk;
		NSString* filter = [[NSString alloc] initWithString:@""];
		NSScanner *scanner = [NSScanner scannerWithString:command];
		if([scanner scanString:@"STAT:" intoString:NULL] &&
		   [scanner scanInt:&con1] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanInt:&con2] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanUpToString:@"," intoString:&filter] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanInt:&preferredRadius] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanInt:&canTalk])
		{
			[connectedPeers setText:[NSString stringWithFormat:@"%d", con1]];
			[connectedUsers setText:[NSString stringWithFormat:@"%d", con2]];
			if(!editingFilter)
			{
				//[channelFilter setString:[[channel titleForSegmentAtIndex:[channel selectedSegmentIndex]]];
				// TODO: not used when using segmented control for channel/filter [channelFilter setString:filter];
				// TODO: not used when using segmented control for channel/filter [channel setText:filter];
				/*if([filter isEqualToString:@"CH1"])
				{
				}
				else if([filter isEqualToString:@"CH2"])
				{
				}
				else if([filter isEqualToString:@"CH3"])
				{
				}
				else if([filter isEqualToString:@"CH4"])
				{
				}
				else if([filter isEqualToString:@"CH5"])
				{
				}
				else if([filter isEqualToString:@"ALL"])
				{
				}
				else
				{
					NSLog(@"Error setting filter");
				}*/
					
			}
			// TODO: handle preferredRadius to set slider...
			[buttonTalk setEnabled:((canTalk == 1) && ([USER_ID length] > 0)) ? true:false];

			/* TODO: add
			// Save settings
			NSUserDefaults *prefs = [NSUserDefaults standardUserDefaults];
			[prefs setDouble:latitude forKey:@"latitude"];
			[prefs setDouble:longitude forKey:@"longitude"];
			[prefs setFloat:slider.value forKey:@"range"];
			[prefs setInteger:[channel selectedSegmentIndex] forKey:@"channel"];
			[prefs synchronize];
			*/
		}
		else
		{
			scanner = [NSScanner scannerWithString:command];
			if([scanner scanString:@"STAT:" intoString:NULL] &&
			   [scanner scanInt:&con1] &&
			   [scanner scanString:@"," intoString:NULL] && 
			   [scanner scanInt:&con2] &&
			   [scanner scanString:@"," intoString:NULL] && 
			   [scanner scanUpToString:@"," intoString:&filter] &&
			   [scanner scanString:@"," intoString:NULL] && 
			   [scanner scanInt:&preferredRadius])
			{				
				[connectedPeers setText:[NSString stringWithFormat:@"%d", con1]];
				[connectedUsers setText:[NSString stringWithFormat:@"%d", con2]];
				if(!editingFilter)
				{
					//[channelFilter setString:[[channel titleForSegmentAtIndex:[channel selectedSegmentIndex]]];
					// TODO: not used when using segmented control for channel/filter [channelFilter setString:filter];
					// TODO: not used when using segmented control for channel/filter [channel setText:filter];
				}
				// TODO: handle preferredRadius to set slider...
				
				if([switchGPS isOn] && [USER_ID length] > 0)
				{
					[buttonTalk setEnabled:TRUE];
				}
				else
				{
					[buttonTalk setEnabled:FALSE];
				}
			}
		}
	} 
	// TODO: add support for GOT2: command which includes username as parameter
	else if([command rangeOfString:@"GOT: "].location != NSNotFound)
	{
		NSString* url = [NSString alloc];
		NSScanner *scanner = [NSScanner scannerWithString:command];
		if([scanner scanString:@"GOT:" intoString:NULL] &&
		   [scanner scanUpToString:@"" intoString:&url])
		{
			//NSLog(url);
			if([url rangeOfString:USER_ID].location == NSNotFound)	// not an audio file sent by self
			{
/*				NSURLConnection *con = [[NSURLConnection alloc] initWithRequest:[[NSURLRequest alloc] initWithURL:[[NSURL alloc] initWithString:url]] delegate:self];
				if(con) 
				{
					receivedData = [[NSMutableData data] retain];
					[con start];
				}
				else
				{
					// TODO: handle error in setting up connection...
				}
 */
#ifdef USE_NEW_AUDIO
				AudioPlayer* player = [[AudioPlayer alloc] init];
				[player playAudioFromUrl:url];
#else
				AudioUrlPlayer* player = [[AudioUrlPlayer alloc] init];
				[player downloadAndPlay:url];
#endif
				// Remember last played audio url
				lastAudioUrl = [NSString stringWithString:url];
				[buttonReplay setEnabled:TRUE];
				[buttonDislike setEnabled:TRUE];
			}
		}			
	}
	else if([command rangeOfString:@"AD: "].location != NSNotFound)
	{
		NSString* adUrl = [NSString alloc];
		NSScanner *scanner = [NSScanner scannerWithString:command];
		if([scanner scanString:@"AD:" intoString:NULL] &&
		   [scanner scanUpToString:@"" intoString:&adUrl])
		{
			// Display ad in browser control
			[webBrowser loadRequest:[NSURLRequest requestWithURL:[NSURL URLWithString:adUrl]]];
		}
	}
	else if([command rangeOfString:@"MSG: "].location != NSNotFound)
	{
		NSString* messageText = [NSString alloc];
		NSScanner *scanner = [NSScanner scannerWithString:command];
		if([scanner scanString:@"MSG:" intoString:NULL] &&
		   [scanner scanUpToString:@"" intoString:&messageText])
		{
			UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"Skeeky Message" message:messageText delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
			UITextField *textField = [[UITextField alloc] initWithFrame:CGRectMake(12.0, 45.0, 260.0, 25.0)];
			[msgView addSubview:textField];
			[msgView show];
			[msgView release];
		}
	}	
	else if([command rangeOfString:@"FOTO: "].location != NSNotFound)
	{
		if(featurePhoto)
		{
			NSString* url = [NSString alloc];
			NSScanner *scanner = [NSScanner scannerWithString:command];
			if([scanner scanString:@"FOTO:" intoString:NULL] &&
			   [scanner scanUpToString:@"" intoString:&url])
			{
				//if([url rangeOfString:USER_ID].location == NSNotFound)	// not an photo file sent by self
				// TODO: make this asynchronous
				UIImage *image = [UIImage imageWithData:[NSData dataWithContentsOfURL:[NSURL URLWithString:url]]];
				[photoView setImage:image]; 
				[photoView setAlpha:1.0f];
				[photoCloseButton setEnabled:TRUE];
			}
		}
	}
	else if([command rangeOfString:@"HELO: "].location != NSNotFound)
	{
		//NSLog(command);
		NSString* serverAddress = [NSString alloc];
		NSString* serviceUrl = [NSString alloc];
		NSString* username = [NSString alloc];
		int serverPort;
		NSScanner *scanner = [NSScanner scannerWithString:command];
		if([scanner scanString:@"HELO:" intoString:NULL] &&
		   [scanner scanUpToString:@"," intoString:&serverAddress] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanInt:&serverPort] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanUpToString:@"," intoString:&serviceUrl] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanUpToString:@"" intoString:&username])
		{
			bool reconnectNecessary = FALSE;
			if(![SERVER_ADDRESS isEqualToString:serverAddress] || (SERVER_PORT != serverPort))
			{
				reconnectNecessary = TRUE;
				[self disconnect];
			}
			[SERVER_ADDRESS setString:serverAddress];
			SERVER_PORT = serverPort;
			[SERVICE_URL setString:serviceUrl];
			[USER_ID setString:username];
			
			if(reconnectNecessary)
			{
				// Force reconnect
				[switchConnected setOn:FALSE];
				[connectedOn setHidden:TRUE];
				[connectedOff setHidden:FALSE];
			}
		}
	}	
	//NSLog(command);
}

-(void)disconnect
{
	try
	{
		[iStream close];
		[oStream close];
		[iStream release];
		[oStream release];
	}
	catch(...)
	{
	}
}
/*
- (void)connection:(NSURLConnection *)connection didReceiveData:(NSData *)data {
	[receivedData appendData:data];
}


- (void)connection:(NSURLConnection *)connection didReceiveResponse:(NSURLResponse *)response {
	[receivedData setLength:0];
}

- (void)connection:(NSURLConnection *)connection didFailWithError:(NSError *)error {
    // release the connection, and the data object
    [connection release];
    // receivedData is declared as a method instance elsewhere
    [receivedData release];
	
    // inform the user
    NSLog(@"Connection failed! Error - %@ %@",
          [error localizedDescription],
          [[error userInfo] objectForKey:NSErrorFailingURLStringKey]);
}

- (void)connectionDidFinishLoading:(NSURLConnection *)connection
{
	NSLog(@"Succeeded! Received %d bytes of data",[receivedData length]);
    //NSString *aStr = [[NSString alloc] initWithData:receivedData encoding:NSASCIIStringEncoding];
    //NSLog(aStr);

	//if([aStr hasPrefix:@"<?xml"])
	//{
	//}
	//else
	{
		// TODO: move following to within callbacks (write asynchronously)
		NSString* tempDir = NSTemporaryDirectory();
		audioFileCounter++;
		NSString* file = [[NSString alloc] initWithFormat:@"/play%d.wav", audioFileCounter];
		NSString* path = [tempDir stringByAppendingString:file];//[tempDir stringByAppendingString:@"/play.wav"];
		NSFileManager* fm = [NSFileManager alloc];
		//[fm removeItemAtPath:path error:NULL];	// make sure last used file is removed 
		if([fm createFileAtPath:path contents:receivedData attributes:nil])
		{
			// ok
			SystemSoundID audio;
			AudioServicesCreateSystemSoundID((CFURLRef)[NSURL fileURLWithPath:path], &audio);
			AudioServicesAddSystemSoundCompletion(audio, NULL, NULL, MyAudioServicesSystemSoundCompletionProc, NULL);
			AudioServicesPlaySystemSound(audio);  		
			//AudioServicesDisposeSystemSoundID(audio);
			[fm removeItemAtPath:path error:NULL];	// make sure last used file is removed 
		}
		else
		{
			// TODO: handle file creation error...
		}
	}
	
	//[aStr release];
 
    // release the connection, and the data object
    [connection release];
    [receivedData release];
}
*/
/*
static void MyAudioServicesSystemSoundCompletionProc(SystemSoundID ssID, void *clientData) {
	AudioServicesRemoveSystemSoundCompletion (ssID);
}
*/

// TODO: put in separate class and set networkActivityIndicatorVisible during upload
- (BOOL)sendHttpRequest:(NSString*)url:(NSString*)requestXml
{
#if 1
	return [httpSender sendHttpRequest:url :requestXml];
#else
	// application/soap+xml; charset=utf-8
	NSData *postData = [requestXml dataUsingEncoding:NSASCIIStringEncoding allowLossyConversion:YES];
	NSString *postLength = [NSString stringWithFormat:@"%d", [postData length]];
	NSMutableURLRequest *request = [[[NSMutableURLRequest alloc] init] autorelease];
	[request setURL:[NSURL URLWithString:url]];
	[request setHTTPMethod:@"POST"];
	[request setValue:postLength forHTTPHeaderField:@"Content-Length"];
	[request setValue:@"application/soap+xml; charset=utf-8" forHTTPHeaderField:@"Content-Type"];
	[request setHTTPBody:postData];
    
	//NSURLConnection *conn=[[NSURLConnection alloc] initWithRequest:request delegate:self];
	NSURLConnection *conn=[[NSURLConnection alloc] initWithRequest:request delegate:nil];
	if (conn)
	{
		// TODO: use received data and delegate self (above) only when we do not crash with GOT: and Web Service reponse
//		receivedData = [[NSMutableData data] retain];
		return TRUE;
	}
	else
	{
		// inform the user that the download could not be made
		return FALSE;
	}
#endif
}

- (IBAction)gotPosition:(double)lat:(double)lon
{
	//NSLog(@"Got position");
	latitude = lat;
	longitude = lon;
	[switchGPS setOn:TRUE];
	[gpsOn setHidden:FALSE];
	[gpsOff setHidden:TRUE];
	// TODO: set timestamp for last known position

	if([switchConnected isOn] && [USER_ID length] > 0)
	{
		[buttonTalk setEnabled:TRUE];
	}
	else
	{
		[buttonTalk setEnabled:FALSE];
	}
}

- (void)timerAudioLimitReached:(NSTimer*)theTimer
{
	[buttonTalk setHighlighted:NO];
	[self stop:self];
}

- (void)timerFireMethod:(NSTimer*)theTimer
{
	if(!bHeloSent)
	{
		bHeloSent = TRUE;
		// Send HELO back to server
		//NSString *heloMsg = [[NSString alloc] initWithString:@"HELO: iPhone,5\n"];
		NSString *heloMsg = [NSString stringWithFormat:@"HELO: iPhone,10,%@,%@,MP3\n", language, deviceID]; // RELEASE_TODO
		NSData* data = [heloMsg dataUsingEncoding: NSASCIIStringEncoding];
		[oStream write:(const uint8_t*)[data bytes] maxLength:[data length]];
		//NSLog(heloMsg);
	}
	else if([self isConnectedToFacebook] && !bFacebookSent && (facebookFriendIDs != NULL))
	{
		try
		{
			NSString *fbidMsg = [NSString stringWithFormat:@"FBID: %@\n", facebookID];
			NSData* data = [fbidMsg dataUsingEncoding: NSASCIIStringEncoding];
			[oStream write:(const uint8_t*)[data bytes] maxLength:[data length]];
			for(NSInteger i = 0; i < [facebookFriendIDs count]; i++)
			{
				NSString *fbfrMsg = [NSString stringWithFormat:@"FBFR: %@\n", [facebookFriendIDs objectAtIndex:i]];
				data = [fbfrMsg dataUsingEncoding: NSASCIIStringEncoding];
				[oStream write:(const uint8_t*)[data bytes] maxLength:[data length]];
			}
			bFacebookSent = TRUE;
		}
		catch(...)
		{
		}
	}
	else
	{
		// Re-connect?
		if(![switchConnected isOn])
		{
			//NSLog(@"Reconnecting\n");
			[self connect:SERVER_ADDRESS];
		}
	}		
	
/*	//NSLog(@"Timer call");
	int radius = slider.value;
	int fraction = (int)((slider.value - (float)radius) * 100);
	// Re-calc to meters
	switch(radius)
	{
		case 0:
			radius = 30;
			radius += 170 * fraction / 100;
			break;
		case 1:
			radius = 200;
			radius += 800 * fraction / 100;
			break;
		case 2:
			radius = 1000;
			radius += (400*10*2*3*1000-1000) * fraction / 100;
			break;
		case 3:
			radius = 400*10*2*3*1000;
			break;
		default:
			radius = 400*10*2*3*1000;	// TODO: handle more properly!
			break;
	}
 */
	int radius = (int)[self calculateRange:slider.value];
	//NSString *infoMsg = [NSString stringWithFormat:@"INFO: %lf,%lf,%d,MP3,%@,%d\n", latitude, longitude, radius, channelFilter, [switchGPS isOn]];
	NSString *infoMsg = [NSString stringWithFormat:@"INFO: %lf,%lf,%d,MP3,%@,%d,%d\n", latitude, longitude, radius, channelFilter, [switchGPS isOn], [switchLanguageFilter isOn]];
	NSData* data = [infoMsg dataUsingEncoding: NSASCIIStringEncoding];
	[oStream write:(const uint8_t*)[data bytes] maxLength:[data length]];
	//NSLog(infoMsg);
		
	// TODO: check last position timestamp, >20s => uncheck GOT_POS switch
}

- (BOOL)textFieldShouldReturn:(UITextField *)theTextField 
{
	/*if (theTextField == channel) {
        [channel resignFirstResponder];
    }*/
	if (theTextField == textAnyChannel)
	{
		[textAnyChannel resignFirstResponder];
		
		// Deselect standard channel
		if([[textAnyChannel text] length] > 0)
		{
			[channel setSelectedSegmentIndex:UISegmentedControlNoSegment];
			[textAnyChannel setTextColor:[UIColor colorWithRed:0.2f green:0.4353f blue:0.8353f alpha:1.0f]];
			[textAnyChannel setFont:[UIFont boldSystemFontOfSize:17.0f]]; 
			[self updateChannelFilter];
		}
	}
	return YES;
}

- (IBAction)channelEditingEnd:(id)sender
{
	// TODO: not used with segmented control [channelFilter setString:[channel text]];
}

- (IBAction)settingsChanged:(id)sender
{
	[self timerFireMethod:timer];
}

- (IBAction)filterEditingBegin:(id)sender
{
	editingFilter = TRUE;
}

- (IBAction)filterEditingEnd:(id)sender
{
	editingFilter = FALSE;
}

- (IBAction)channelChanged:(id)sender
{
	if(featureTextChannel)
	{
		[textAnyChannel setTextColor:[UIColor blackColor]];
		[textAnyChannel setFont:[UIFont systemFontOfSize:17.0f]]; 
	}
	[self updateChannelFilter]; 
}

- (IBAction)switchLanguageFilterChanged:(id)sender
{
	[self updateChannelFilter]; 
}

- (void)updateChannelFilter
{
	if([switchLanguageFilter isOn])
	{
		if([channel selectedSegmentIndex] == UISegmentedControlNoSegment)
		{
			[channelFilter setString:[[[textAnyChannel text] stringByAppendingString:@"-"] stringByAppendingString:language]];
		}
		else
		{
			NSString* filter = [[[channel titleForSegmentAtIndex:[channel selectedSegmentIndex]] stringByAppendingString:@"-"] stringByAppendingString:language];
			[channelFilter setString:filter];
		}
	}
	else
	{
		if([channel selectedSegmentIndex] == UISegmentedControlNoSegment)
		{
			[channelFilter setString:[textAnyChannel text]];
		}
		else
		{
			[channelFilter setString:[channel titleForSegmentAtIndex:[channel selectedSegmentIndex]]];
		}
	}
	
	if([self isOnFacebookChannel])
	{
		if(![self isConnectedToFacebook])
		{
			if(!connectingToFacebook)
			{
				[self connectToFacebook];
			}
		}
	}
	// TODO: [saveSettings];
}

- (double)calculateRange:(double)sliderValue
{
	double range = slider.value;
	range = ranges[(int)sliderValue];
 	if(range >= 19113000) 
	{
		range = 24000000;
	}
	else
	{
		if(range < 1000)
		{
			range = round(range / 10) * 10;
		}
		else if(range < 10000)
		{
			range = round(range / 100) * 100;
		}
		else if(range < 100000)
		{
			range = round(range / 1000) * 1000;
		}
		else if(range < 1000000)
		{
			range = round(range / 10000) * 10000;
		}
		else if(range < 10000000)
		{
			range = round(range / 100000) * 100000;
		}
		else if(range < 100000000)
		{
			range = round(range / 1000000) * 1000000;
		}
		else if(range < 1000000000)
		{
			range = round(range / 10000000) * 10000000;
		}
	}
	
	return range;
}

- (IBAction)radiusValueChanged:(id)sender
{
	double range = [self calculateRange:slider.value];
 	if(range >= 19113000) 
	{
		range = 24000000;
		[labelRange setText:@"∞"];
	}
	else
	{
/*		if(range < 1000)
		{
			range = round(range / 10) * 10;
		}
		else if(range < 10000)
		{
			range = round(range / 100) * 100;
		}
		else if(range < 100000)
		{
			range = round(range / 1000) * 1000;
		}
		else if(range < 1000000)
		{
			range = round(range / 10000) * 10000;
		}*/
		if(range >= 1000.0)
		{
			[labelRange setText:[NSString stringWithFormat:@"%.0lf km", range / 1000]];
		}
		else
		{
			[labelRange setText:[NSString stringWithFormat:@"%.0lf m", range]];
		}
	}
}

// allow only legal letters
- (BOOL)textField:(UITextField *)textField shouldChangeCharactersInRange:(NSRange)range replacementString:(NSString *)string
{
    NSCharacterSet *cs = [[NSCharacterSet characterSetWithCharactersInString:CHANNEL_TEXT_CHARACTERS] invertedSet];
    NSString *filtered = [[string componentsSeparatedByCharactersInSet:cs] componentsJoinedByString:@""];
    return [string isEqualToString:filtered];
}

/* BEGIN: In app purchase handling... */

- (void)hideTextChannelFeature
{
	//[labelAnyChannel setHidden:TRUE];
	[textAnyChannel setHidden:TRUE];
	//[buttonInfo setHidden:TRUE];
	//[textAnyChannelTemp setHidden:TRUE];
	[buttonBuyNow setHidden:TRUE];
}

- (void)turnOffTextChannelFeature
{
	//[labelAnyChannel setEnabled:FALSE];
	[textAnyChannel setEnabled:FALSE];
	//[buttonInfo setHidden:FALSE];
	//[textAnyChannelTemp setHidden:FALSE];
	[buttonBuyNow setHidden:FALSE];
}

- (void)turnOnTextChannelFeature
{
	//[labelAnyChannel setEnabled:TRUE];
	[textAnyChannel setEnabled:TRUE];
	//[buttonInfo setHidden:TRUE];
	//[textAnyChannelTemp setHidden:TRUE];
	[buttonBuyNow setHidden:TRUE];
}

- (IBAction)info:(id)sender
{
	// TODO: check feature...etc.
	/*if ([SKPaymentQueue canMakePayments])
	{
		// Display a store to the user.
	}
	else
	{
		// Warn the user that purchases are disabled.
	}*/
	
	// Start in app purchase
	/* TODO: SKPayment *payment = [SKPayment paymentWithProductIdentifier:kFeatureTextChannel];
	[[SKPaymentQueue defaultQueue] addPayment:payment];
	*/
	// TODO: remove
	[self turnOnTextChannelFeature];
}

- (void) requestProductData
{
	SKProductsRequest *request= [[SKProductsRequest alloc] initWithProductIdentifiers: 
								 [NSSet setWithObjects:kFeatureTextChannel,kFeaturePhoto,nil]];
	request.delegate = self;
	[request start];
}

- (void)productsRequest:(SKProductsRequest *)request didReceiveResponse:(SKProductsResponse *)response
{
    NSArray *products = response.products;
	bool bTextChannel = FALSE;
	for(int n = 0; n < [products count]; n++)
	{
		SKProduct* product = [products objectAtIndex:n];
		NSString* productId = [product productIdentifier];
		if([productId isEqualToString:kFeatureTextChannel])
		{
			bTextChannel = TRUE;
		}
		else if([productId isEqualToString:kFeaturePhoto])
		{
			// TODO: NOT NEEDED? featurePhoto = TRUE;
		}
	}
	
    // TODO: populate UI? => when we have more features
	//if([myProduct count] == 0)
	if(!bTextChannel)
	{
		// Hide channel text box etc.
		[self hideTextChannelFeature];
	}
    [request autorelease];
}

- (IBAction)buyNow:(id)sender
{
	if ([SKPaymentQueue canMakePayments])
	{
		// Display a store to the user => initiate in app purchase
		SKPayment *payment = [SKPayment paymentWithProductIdentifier:kFeatureTextChannel];
		[[SKPaymentQueue defaultQueue] addPayment:payment];
	}
	else
	{
		// Warn the user that purchases are disabled.
		UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"Skeeky Warning" message:@"In app purchases are disabled for current user!" delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
		[msgView show];
		[msgView release];
	}
	
	// Start in app purchase
	/* TODO: SKPayment *payment = [SKPayment paymentWithProductIdentifier:kFeatureTextChannel];
	 [[SKPaymentQueue defaultQueue] addPayment:payment];
	 */
	// TODO: remove
//	[self turnOnTextChannelFeature];
//	featureTextChannel = TRUE;	// TODO: move?
//	[self saveSettings];
}

// Called from InAppPurchaseStoreObserver
- (void) recordTransaction: (SKPaymentTransaction *)transaction
{
	if ([transaction.payment.productIdentifier isEqualToString:kFeatureTextChannel])
	{
		featureTextChannel = TRUE;
		[textAnyChannel setText:@"CH6"];
		[self saveSettings];
	}
	else if ([transaction.payment.productIdentifier isEqualToString:kFeaturePhoto])
	{
		featurePhoto = TRUE;
		[self saveSettings];
	}
}

// Called from InAppPurchaseStoreObserver
- (void) provideContent: (NSString*)productIdentifier
{
	if([productIdentifier isEqualToString:kFeatureTextChannel])
	{
		[self turnOnTextChannelFeature];
	}
	else if([productIdentifier isEqualToString:kFeaturePhoto])
	{
		// TODO: do we need to do anything here?
	}
}

- (void) failedTransaction: (SKPaymentTransaction *)transaction
{
	// Inform the user that in app purchase failed => not so good, an error seems to occur if the feature is already installed
	//   NSLog([transaction.error localizedDescription]);
	//UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"Skeeky Error" message:@"In app purchase failed!" delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
	//[msgView show];
	//[msgView release];
}

/* END: In app purchase handling... */

// Dismisses the email composition interface when users tap Cancel or Send. Proceeds to update the message field with the result of the operation.

- (void)mailComposeController:(MFMailComposeViewController*)controller didFinishWithResult:(MFMailComposeResult)result error:(NSError*)error
{ 
	// Notifies users about errors associated with the interface
	switch (result)
	{
		case MFMailComposeResultCancelled:
			break;
		case MFMailComposeResultSaved:
			break;
		case MFMailComposeResultSent:
			break;
		case MFMailComposeResultFailed:
			break;
			
		default:
		{
			UIAlertView *alert = [[UIAlertView alloc] initWithTitle:@"Email" message:@"Sending Failed - Unknown Error :-("
														   delegate:self cancelButtonTitle:@"OK" otherButtonTitles: nil];
			[alert show];
			[alert release];
		}
			
			break;
	}
	[self dismissModalViewControllerAnimated:YES];
}

- (IBAction)invite:(id)sender
{

	if([self isOnFacebookChannel] && bFacebookSent)
	{
		//NSString *msg = [NSString stringWithFormat:@"I am on Skreeky now! (channel = %@). Message sent from my Skreeky app. Download at http://skreeky.com/download", channelFilter];
		//[NSThread detachNewThreadSelector:@selector(postFacebookWallMessage) toTarget:self withObject:nil];  
		//[self performSelectorOnMainThread:@selector(postFacebookWallMessage) withObject:nil waitUntilDone:NO]; 
		[self postFacebookWallMessage];
	}
	else
	{
		if([MFMailComposeViewController canSendMail] == YES)
		{
			NSString *body = [NSString stringWithFormat:@"I am on Skreeky now! (channel = %@)\n\nMessage sent from my Skreeky app.\n\nDownload at http://skreeky.com/download.", channelFilter];
			// Use http://blog.mugunthkumar.com/coding/iphone-tutorial-in-app-email/
			MFMailComposeViewController *picker = [[MFMailComposeViewController alloc] init];
			picker.mailComposeDelegate = self;// &lt;- very important step if you want feedbacks on what the user did with your email sheet
			[picker setSubject:@"Skreeky"];	
			[picker setMessageBody:body isHTML:NO]; // depends. Mostly YES, unless you want to send it as plain text (boring)
			picker.navigationBar.barStyle = UIBarStyleBlack; // choose your style, unfortunately, Translucent colors behave quirky.
			[self presentModalViewController:picker animated:YES];
			[picker release];	
		}
		else 
		{
			UIAlertView *alert = [[UIAlertView alloc] initWithTitle:@"Invite" message:@"Unable to send invite since it is not possible to send mail."
														   delegate:self cancelButtonTitle:@"OK" otherButtonTitles: nil];
			[alert show];
			[alert release];
		}

	}
}

- (void)session:(FBSession*)session didLogin:(FBUID)uid
{
	NSLog(@"User with id %lld logged in.", uid);
	facebookID = [[NSString alloc] initWithFormat:@"%lld", uid];
	[self getFacebookFriends];
	// TODO: use retain on session and/or keep it here? Or, remember to set fbDialog to NULL, and release it in exit...
	//fbDialog = [[[FBStreamDialog alloc] initWithSession:session] autorelease];
	//[fbDialog retain];
	connectingToFacebook = FALSE;
}

- (void)resetFacebook
{
	connectingToFacebook = FALSE;
	if(facebookID != NULL)
	{
		[facebookID release];
		facebookID = NULL;
	}
	if(fbSession != NULL)
	{
		[fbSession.delegates removeObject:self];
		[fbSession release];
		fbSession = NULL;
	}
	if(facebookFriendIDs != NULL)
	{
		[facebookFriendIDs release];
		facebookFriendIDs = NULL;
	}
}

/**
 * Called when a user closes the login dialog without logging in.
 */
- (void)sessionDidNotLogin:(FBSession*)session
{
	[self resetFacebook];
	[channel setSelectedSegmentIndex:0];
}

/**
 * Called when a session is about to log out.
 */
- (void)session:(FBSession*)session willLogout:(FBUID)uid
{
	[self resetFacebook];
	[channel setSelectedSegmentIndex:0];
}

/**
 * Called when a session has logged out.
 */
- (void)sessionDidLogout:(FBSession*)session
{
	[self resetFacebook];
	[channel setSelectedSegmentIndex:0];
}

- (void)connectToFacebook
{
	connectingToFacebook = TRUE;
	bFacebookSent = FALSE;
	if(facebookID != NULL)	// reset facebook ID in order for FBID and FBFR to be sent again
	{
		[facebookID release];
		facebookID = NULL;
	}

	if(fbSession == NULL)
	{
		fbSession = [FBSession sessionForApplication:@"133028176710669" secret:@"4fb02ffbd4782a8eb2ab1724714a78a5" delegate:self];
		[fbSession retain];
	}

	if([fbSession resume] == NO)
	{
		FBLoginDialog* dialog = [[[FBLoginDialog alloc] initWithSession:fbSession] autorelease];
		[dialog show];
	}	
}

- (void)postFacebookWallMessage//:(NSString*)message
{
	//NSAutoreleasePool *pool = [[NSAutoreleasePool alloc] init];
	FBStreamDialog* dialog = [[[FBStreamDialog alloc] initWithSession:fbSession] autorelease];
	
	// TODO: set correct message here....
    dialog.userMessagePrompt = @"Message";
    dialog.attachment = [NSString stringWithFormat:@"{\"name\":\"%@\",\"href\":\"http://www.skreeky.com/\",\"caption\":\"%@\",\"description\":\"\",\"media\":[{\"type\":\"image\",\"src\":\"http://skreeky.com/images/logo_square_mobile.gif\",\"href\":\"http://www.skreeky.com/\"}]}",
                         @"Skreeky", @"I am on Skreeky now! (channel = Facebook). Message sent from my Skreeky app. Download at http://skreeky.com/download."];
	
    //dialog.actionLinks = @"[{\"text\":\"Get MyGrades!\",\"href\":\"http://www.raywenderlich.com/\"}]";
    //dialog.targetId = @"99999999"; //I use one of my friends uid
    [dialog show];
	//[pool release];
/*	
	// http://www.mobisoftinfotech.com/blog/iphone/iphone-fbconnect-facebook-connect-tutorial/
	FBStreamDialog* dialog = [[[FBStreamDialog alloc] init] autorelease];
	dialog.delegate = self;
	dialog.userMessagePrompt = @"message";
	//NSString *msg = [NSString stringWithFormat:@"I am on Skreeky now! (channel = %@). Message sent from my Skreeky app. Download at http://skreeky.com/download", channelFilter];
//	dialog.attachment = [NSString stringWithFormat:@"{\"name\":\"Facebook Connect for iPhone\",\"href\":\"http://developers.facebook.com/connect.phptab=iphone\",\"caption\":\"Caption\",\"description\":\"Description\",\"media\":[{\"type\":\"image\",\"src\":\"http://img40.yfrog.com/img40/5914/iphoneconnectbtn.jpg\",\"href\":\"http://developers.facebook.com/connect.php?tab=iphone/\"}],\"properties\":{\"another link\":{\"text\":\"Facebook home page\",\"href\":\"http://www.facebook.com\"}}}"];
	//dialog.attachment = [[NSString alloc] initWithFormat:@"{\"name\":\"%@ is XYZ\",\"href\":\"http://URL/\",\"caption\":\"{*actor*} is blah blah.\",\"description\":\"Larger message\",\"media\":[{\"type\":\"image\",\"src\":\"http://image\",\"href\":\"http://URL\"}],\"properties\":{\"Call to action\":{\"text\":\"LINK1\",\"href\":\"http://URL1\"},\" Or\":{\"text\":\"LINK2\",\"href\":\"http://URL2\"}}}",@"johan"]; 
    
	/	
	dialog.attachment = @"{\"name\":\"Facebook iPhone SDK\","
		"\"href\":\"http://developers.facebook.com/connect.php?tab=iphone\","
		"\"caption\":\"Skreeky\",\"description\":\"I am on Skreeky no! (channe = Facebook). Message sent from my Skreeky app. Download at http://skreeky.com/download\","
		"\"media\":[{\"type\":\"image\","
			"\"src\":\"http://img40.yfrog.com/img40/5914/iphoneconnectbtn.jpg\","
			"\"href\":\"http://skreeky.com/download\"}],"
		"\"properties\":{\"another link\":{\"text\":\"Facebook home page\",\"href\":\"http://www.facebook.com\"}}}";
		//"}";
 /
	// replace this with a friend's UID
	// dialog.targetId = @"999999";
	[dialog show];*/
}

- (IBAction)channelFacebook:(id)sender
{
	[textAnyChannel resignFirstResponder];
	[textAnyChannel setText:@"Facebook"];
	[channel setSelectedSegmentIndex:UISegmentedControlNoSegment];
	[textAnyChannel setTextColor:[UIColor colorWithRed:0.2f green:0.4353f blue:0.8353f alpha:1.0f]];
	[textAnyChannel setFont:[UIFont boldSystemFontOfSize:17.0f]]; 
	[self updateChannelFilter];
}

- (bool)isOnFacebookChannel
{
	return [[channelFilter uppercaseString] hasPrefix:@"FACEBOOK"];
}


- (bool)isConnectedToFacebook
{
	return (facebookID != NULL);
}

// Code from: http://www.iphonedevsdk.com/forum/iphone-sdk-development/18929-loading-friends-list-facebook.html
-(void)getFacebookFriends
{
	NSString* fql = [NSString stringWithFormat:@"select uid from user where uid == %lld", fbSession.uid];
	NSDictionary* params = [NSDictionary dictionaryWithObject:fql forKey:@"query"];
	[[FBRequest requestWithDelegate:self] call:@"facebook.friends.get" params:params];
}

// Code from: http://www.iphonedevsdk.com/forum/iphone-sdk-development/18929-loading-friends-list-facebook.html
- (void)request:(FBRequest*)request didLoad:(id)result 
{
	facebookFriendIDs = [[NSMutableArray alloc] initWithCapacity:[result count]];
	for(int n = 0; n < [result count]; n++)
	{
		NSDictionary* user = [result objectAtIndex:n];
		NSString* uid = [user objectForKey:@"uid"];
		[facebookFriendIDs addObject:uid];
	}
}

- (IBAction)dislike:(id)sender {
	if(lastAudioUrl != NULL)
	{
		NSString *infoMsg = [NSString stringWithFormat:@"BLCK: %@\n", lastAudioUrl];
		NSData* data = [infoMsg dataUsingEncoding: NSASCIIStringEncoding];
		[oStream write:(const uint8_t*)[data bytes] maxLength:[data length]];
		[buttonDislike setEnabled:FALSE];
	}
}

- (IBAction)replay:(id)sender {
	if(lastAudioUrl != NULL)
	{
#ifdef USE_NEW_AUDIO
	    AudioPlayer* player = [[AudioPlayer alloc] init];
	    [player playAudioFromUrl:lastAudioUrl];
#else
	    AudioUrlPlayer* player = [[AudioUrlPlayer alloc] init];
		[player downloadAndPlay:lastAudioUrl];
#endif
	}
}

- (IBAction)closePhotoView:(id)sender {
	[photoView setAlpha:0.0f];
	[photoCloseButton setEnabled:FALSE];
}

- (IBAction)photo:(id)sender {
	if (![UIImagePickerController isSourceTypeAvailable:UIImagePickerControllerSourceTypeCamera]) 
	{
		UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"No camera" message:@"No camera detected! Photos can not be sent." delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
		UITextField *textField = [[UITextField alloc] initWithFrame:CGRectMake(12.0, 45.0, 260.0, 25.0)];
		[msgView addSubview:textField];
		[msgView show];
		[msgView release];
        return;
	}
/*
	if(!featurePhoto)
	{
		if ([SKPaymentQueue canMakePayments])
		{
			// Display a store to the user => initiate in app purchase
			SKPayment *payment = [SKPayment paymentWithProductIdentifier:kFeaturePhoto];
			[[SKPaymentQueue defaultQueue] addPayment:payment];
		}
		else
		{
			// Warn the user that purchases are disabled.
			UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"Skeeky Warning" message:@"In app purchases are disabled for current user! Photo feature can not be purchased." delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
			[msgView show];
			[msgView release];
		}
		return;
	}
*/	
	/*
    UIImagePickerController* picker = [[UIImagePickerController alloc] init];
    picker.sourceType = UIImagePickerControllerSourceTypeCamera;
	picker.allowsEditing = NO;
    picker.delegate = self;
    //picker.allowsEditing = YES;
	
    // Picker is displayed asynchronously.
    [self presentModalViewController:picker animated:YES];
	//[picker release];
	 */
	[self saveSettings];
	
	// http://stackoverflow.com/questions/2878947/getting-using-two-stage-rotation-animation-warning-with-uiimagepickercontroller
	UIImagePickerController* picker = [[UIImagePickerController alloc] init];
    picker.sourceType = UIImagePickerControllerSourceTypeCamera;
	picker.allowsEditing = NO;
    picker.delegate = self;
	[[[UIApplication sharedApplication] keyWindow] setRootViewController:picker];
	[self presentModalViewController:picker animated:NO];
}
- (void)imagePickerControllerDidCancel:(UIImagePickerController *)picker
{
	[picker dismissModalViewControllerAnimated:NO];
	[[[UIApplication sharedApplication] keyWindow] setRootViewController:self];
	[picker release];
	[self loadSettings];
}

- (void)imagePickerController:(UIImagePickerController *)picker didFinishPickingMediaWithInfo:(NSDictionary *)info {
	[picker dismissModalViewControllerAnimated:NO];
	[[[UIApplication sharedApplication] keyWindow] setRootViewController:self];
    UIImage* image = [info objectForKey:@"UIImagePickerControllerOriginalImage"];
	
	// Resize   (http://stackoverflow.com/questions/612131/whats-the-easiest-way-to-resize-optimize-an-image-size-with-the-iphone-sdk)
	CGSize newSize;
	newSize.width = 320;
	newSize.height = 240;
	UIGraphicsBeginImageContext( newSize );
	[image drawInRect:CGRectMake(0,0,newSize.width,newSize.height)];
	UIImage* newImage = UIGraphicsGetImageFromCurrentImageContext();
	UIGraphicsEndImageContext();
	
	// Get JPEG data
	NSData *dataForJPEGFile = UIImageJPEGRepresentation(newImage, 0.6);

	// In-app purchase needed?
	if(!featurePhoto)
	{
		if ([SKPaymentQueue canMakePayments])
		{
			// Display info that in app purchase is about to start
			UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"Skeeky Photo Feature" message:@"In app purchase needed to use photo sharing." delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
			[msgView show];
			[msgView release];

			// Display a store to the user => initiate in app purchase
			SKPayment *payment = [SKPayment paymentWithProductIdentifier:kFeaturePhoto];
			[[SKPaymentQueue defaultQueue] addPayment:payment];
		}
		else
		{
			// Warn the user that purchases are disabled.
			UIAlertView *msgView = [[UIAlertView alloc] initWithTitle:@"Skeeky Warning" message:@"In app purchases are disabled for current user! Photo feature can not be purchased." delegate:self cancelButtonTitle:@"OK" otherButtonTitles:nil];
			[msgView show];
			[msgView release];
		}
		[picker release];
		return;
	}
	
	// Upload photofile://localhost/Developer/Examples/iPhone/SpotCom
	NSString* requestXml = [[NSString alloc] initWithString:@"<?xml version=\"1.0\" encoding=\"utf-8\"?><soap12:Envelope xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:soap12=\"http://www.w3.org/2003/05/soap-envelope\"><soap12:Body><SharePhoto xmlns=\"http://skreeky.com\"><username>USERNAME</username><latitude>LATITUDE</latitude><longitude>LONGITUDE</longitude><photoFile>PHOTO_DATA</photoFile><filter>FILTER</filter><ext>jpg</ext></SharePhoto></soap12:Body></soap12:Envelope>"];
	NSString* photoFileData = [Base64 encode:(const uint8_t*)[dataForJPEGFile bytes] length:[dataForJPEGFile length]];
	NSString* xml = [requestXml stringByReplacingOccurrencesOfString:@"PHOTO_DATA" withString:photoFileData];
	NSString* filter = [[NSString alloc] initWithString:channelFilter];
	NSString* xml2 = [xml stringByReplacingOccurrencesOfString:@"FILTER" withString:filter];
	NSString* xml3 = [xml2 stringByReplacingOccurrencesOfString:@"USERNAME" withString:USER_ID];
	NSString* xml4 = [xml3 stringByReplacingOccurrencesOfString:@"LATITUDE" withString:[[NSString alloc] initWithFormat:@"%f", latitude]];
	NSString* xml5 = [xml4 stringByReplacingOccurrencesOfString:@"LONGITUDE" withString:[[NSString alloc] initWithFormat:@"%f", longitude]];
	[self sendHttpRequest:SERVICE_URL:xml5];
	
	[picker release];
	//imagePicker = nil;
	[self loadSettings];
}
@end
