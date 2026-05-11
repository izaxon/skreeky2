//
//  AudioUrlPlayer.h
//  SpotCom
//
//  Created by Johan Isaksson on 2009-11-13.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import <Foundation/Foundation.h>


@interface AudioUrlPlayer : NSObject {
	NSMutableData* receivedData;
}

- (void)connection:(NSURLConnection *)connection didReceiveData:(NSData *)data;
- (void)connection:(NSURLConnection *)connection didReceiveResponse:(NSURLResponse *)response;
- (void)connection:(NSURLConnection *)connection didFailWithError:(NSError *)error;
- (void)connectionDidFinishLoading:(NSURLConnection *)connection;
- (void)downloadAndPlay:(NSString *)url;

@end
