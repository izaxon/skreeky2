//
//  AudioPlayer.h
//  TestVaaS
//
//  Created by Johan Isaksson on 2009-11-12.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import <Foundation/Foundation.h>
#import <AVFoundation/AVAudioPlayer.h>

@protocol AudioPlayerDelegate;

@interface AudioPlayer : NSObject <AVAudioPlayerDelegate> {
	NSMutableData* receivedData;
	id<AudioPlayerDelegate> delegate;
}

+ (void) playAudio:(NSString*)url;
- (void) playAudioFromUrl:(NSString*)url;
- (void)connection:(NSURLConnection *)connection didReceiveData:(NSData *)data;
- (void)connection:(NSURLConnection *)connection didReceiveResponse:(NSURLResponse *)response;
- (void)connection:(NSURLConnection *)connection didFailWithError:(NSError *)error;
- (void)connectionDidFinishLoading:(NSURLConnection *)connection;
- (void)audioPlayerDidFinishPlaying:(AVAudioPlayer *)player successfully:(BOOL)flag;
- (void)audioPlayerDecodeErrorDidOccur:(AVAudioPlayer *)player error:(NSError *)error;

@property(assign) id<AudioPlayerDelegate> delegate;  

@end

@protocol AudioPlayerDelegate <NSObject>
@optional 
- (void)audioPlayerDidFinishPlaying:(AudioPlayer *)audioPlayer;
@end


