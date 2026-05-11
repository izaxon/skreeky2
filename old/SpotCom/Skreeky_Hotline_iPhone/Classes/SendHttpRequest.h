//
//  SendHttpRequest.h
//  SpotCom
//
//  Created by Johan Isaksson on 2009-12-13.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import <Foundation/Foundation.h>


@interface SendHttpRequest : NSObject {

}

- (BOOL)sendHttpRequest:(NSString*)url:(NSString*)requestXml;
- (void)connection:(NSURLConnection *)connection didReceiveData:(NSData *)data;
- (void)connection:(NSURLConnection *)connection didReceiveResponse:(NSURLResponse *)response;
- (void)connection:(NSURLConnection *)connection didFailWithError:(NSError *)error;
- (void)connectionDidFinishLoading:(NSURLConnection *)connection;

@end
