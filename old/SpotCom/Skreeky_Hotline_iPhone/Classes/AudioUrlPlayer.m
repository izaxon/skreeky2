//
//  AudioUrlPlayer.m
//  SpotCom
//
//  Created by Johan Isaksson on 2009-11-13.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import "AudioUrlPlayer.h"
#include "AudioToolbox/AudioServices.h"

@implementation AudioUrlPlayer

static int audioFileCounter = 1;

static void MyAudioServicesSystemSoundCompletionProc(SystemSoundID ssID, void *clientData) {
	AudioServicesRemoveSystemSoundCompletion (ssID);
}

- (void)downloadAndPlay:(NSString *)url
{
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
    //NSLog(@"Connection failed! Error - %@ %@",
    //      [error localizedDescription],
    //      [[error userInfo] objectForKey:NSErrorFailingURLStringKey]);
}

- (void)connectionDidFinishLoading:(NSURLConnection *)connection
{
	//NSLog(@"Succeeded! Received %d bytes of data",[receivedData length]);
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
	
    // release the connection, and the data object
    [connection release];
    [receivedData release];
}

@end
