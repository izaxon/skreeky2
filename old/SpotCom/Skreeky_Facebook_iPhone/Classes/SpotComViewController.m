//
//  SpotComViewController.m
//  SpotCom
//
//  Created by Johan Isaksson on 2009-08-07.
//  Copyright Izaxon AB 2009. All rights reserved.
//

#import "SpotComViewController.h"
//#import <CFNetwork/CFNetwork.h>
//#import <CFNetwork/CFHost.h>
#include "AudioToolbox/AudioServices.h"

@implementation SpotComViewController
@synthesize connectedPeers;
@synthesize connectedUsers;
@synthesize switchConnected;
@synthesize switchGPS;
@synthesize recorder;

static void MyAudioServicesSystemSoundCompletionProc(SystemSoundID ssID, void *clientData);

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
    [super dealloc];
}


- (IBAction)talk:(id)sender {
	AQRecorder* recorder = [AQRecorder alloc];

}


- (IBAction)stop:(id)sender {
}

- (IBAction)connect:(NSString*)urlStr
{
/*	NSURL *website = [NSURL URLWithString:urlStr];
	if (!website) {
		NSLog(@"%@ is not a valid URL");
		return;
	}*/
	//NSHost *host = [NSHost hostWithName:[website host]];
	//CFHost *host = [CFHost hostWithName:[website host]];
	// iStream and oStream are instance variables
	//[NSStream getStreamsToHost:host port:88 inputStream:&iStream outputStream:&oStream];
	
	// Reset bytes read counter
	bytesRead = 0;//[[NSNumber alloc] initWithInt:0];	// TODO: release...where?
	audioFileCounter = 0;	// TODO: move...
	
	[self getStreamsToHostNamed:urlStr port:88 inputStream:&iStream outputStream:&oStream];
	
	[iStream retain];
	[oStream retain];
	[iStream setDelegate:self];
	[oStream setDelegate:self];
	[iStream scheduleInRunLoop:[NSRunLoop currentRunLoop] forMode:NSDefaultRunLoopMode];
	[oStream scheduleInRunLoop:[NSRunLoop currentRunLoop] forMode:NSDefaultRunLoopMode];
	[iStream open];
	[oStream open];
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
			break;
		case NSStreamEventErrorOccurred:
		case NSStreamEventEndEncountered:
			[switchConnected setOn:FALSE];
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
						//NSLog(str);
						// TODO: handle command/str here...
						[self process:str];
					}
					/*
					NSString* last = [listItems objectAtIndex:[listItems count] - 1];
					if([last length] > 0)	// keep?
					{
					}
					*/
				}
				
				//NSLog(aStr);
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

	if([command rangeOfString:@"STAT: "].location != NSNotFound)
	{
		int con1;
		int con2;
		NSScanner *scanner = [NSScanner scannerWithString:command];
		/*bool ok = [scanner scanString:@"STAT:" intoString:NULL];
		ok = [scanner scanInt:&con1];
		ok = [scanner scanString:@"," intoString:NULL]; 
		ok = [scanner scanInt:&con2];*/
		if([scanner scanString:@"STAT:" intoString:NULL] &&
		   [scanner scanInt:&con1] &&
		   [scanner scanString:@"," intoString:NULL] && 
		   [scanner scanInt:&con2])
		{
			//NSLog(@"match");
			[connectedPeers setText:[NSString stringWithFormat:@"%d", con1]];
			[connectedUsers setText:[NSString stringWithFormat:@"%d", con2]];
		}
	} 
	else if([command rangeOfString:@"GOT: "].location != NSNotFound)
	{
		NSString* url = [NSString alloc];
		NSScanner *scanner = [NSScanner scannerWithString:command];
		if([scanner scanString:@"GOT:" intoString:NULL] &&
		   [scanner scanUpToString:@"" intoString:&url])
		{
			NSLog(url);
			NSURLConnection *con = [[NSURLConnection alloc] initWithRequest:[[NSURLRequest alloc] initWithURL:[[NSURL alloc] initWithString:url]] delegate:self];
			if(con) 
			{
				receivedData = [[NSMutableData data] retain];
				[con start];
			}
			else
			{
				// TODO: handle error in setting up connection...
			}
		}			
	}
		
	NSLog(command);
}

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
    // do something with the data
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
	}
	else
	{
		// TODO: handle file creation error...
	}
    // receivedData is declared as a method instance elsewhere
    NSLog(@"Succeeded! Received %d bytes of data",[receivedData length]);
	
    // release the connection, and the data object
    [connection release];
    [receivedData release];

	[fm removeItemAtPath:path error:NULL];	// make sure last used file is removed 
}

static void MyAudioServicesSystemSoundCompletionProc(SystemSoundID ssID, void *clientData) {
	AudioServicesRemoveSystemSoundCompletion (ssID);
}
		
@end
