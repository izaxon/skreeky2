//
//  AudioPlayer.m
//  TestVaaS
//
//  Created by Johan Isaksson on 2009-11-12.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import "AudioPlayer.h"

@implementation AudioPlayer

@synthesize delegate;

+(void) playAudio:(NSString*)url
{
	NSURL* url2 = [[NSURL alloc] initWithString:url];
	NSError *error;
	AVAudioPlayer* audioPlayer = [[AVAudioPlayer alloc] initWithContentsOfURL:url2 error:&error];
	if (audioPlayer == nil)
	{
		//NSLog([error description]);
	}
	else
	{
		[audioPlayer play];
	}
}

-(void) playAudioFromUrl:(NSString*)url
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
	NSError *error;
	AVAudioPlayer* player = [[AVAudioPlayer alloc] initWithData:receivedData error:&error];
	if (player == nil)
	{
	//	NSLog([error description]);
	}
	else
	{
		[player setDelegate:self];
		// http://stackoverflow.com/questions/613758/setting-avaudioplayer-volume-to-the-users-ring-volume
		[player setVolume:1.0f];
		[player prepareToPlay];
		if([player play])
		{
			[UIApplication sharedApplication].networkActivityIndicatorVisible = YES;
		}
	}
	
    // release the connection, and the data object
    [connection release];
    [receivedData release];
}

- (void)audioPlayerDidFinishPlaying:(AVAudioPlayer *)player successfully:(BOOL)flag
{
	[player setDelegate:nil];
	[player release];
	[UIApplication sharedApplication].networkActivityIndicatorVisible = NO;
	[delegate audioPlayerDidFinishPlaying:self];
}

- (void)audioPlayerDecodeErrorDidOccur:(AVAudioPlayer *)player error:(NSError *)error
{
	[player setDelegate:nil];
	[player release];
	[UIApplication sharedApplication].networkActivityIndicatorVisible = NO;
}


@end
