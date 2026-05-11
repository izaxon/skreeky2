//
//  SendHttpRequest.m
//  SpotCom
//
//  Created by Johan Isaksson on 2009-12-13.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import "SendHttpRequest.h"

@implementation SendHttpRequest

- (BOOL)sendHttpRequest:(NSString*)url:(NSString*)requestXml
{
	// application/soap+xml; charset=utf-8
	NSData *postData = [requestXml dataUsingEncoding:NSASCIIStringEncoding allowLossyConversion:YES];
	NSString *postLength = [NSString stringWithFormat:@"%d", [postData length]];
	NSMutableURLRequest *request = [[[NSMutableURLRequest alloc] init] autorelease];
	[request setURL:[NSURL URLWithString:url]];
	[request setHTTPMethod:@"POST"];
	[request setValue:postLength forHTTPHeaderField:@"Content-Length"];
	[request setValue:@"application/soap+xml; charset=utf-8" forHTTPHeaderField:@"Content-Type"];
	[request setHTTPBody:postData];
    
	NSURLConnection *conn=[[NSURLConnection alloc] initWithRequest:request delegate:self];
	if (conn)
	{
		[UIApplication sharedApplication].networkActivityIndicatorVisible = YES;
		return TRUE;
	}
	else
	{
		// inform the user that the download could not be made
		return FALSE;
	}	
}

- (void)connection:(NSURLConnection *)connection didReceiveData:(NSData *)data
{
}

- (void)connection:(NSURLConnection *)connection didReceiveResponse:(NSURLResponse *)response
{
}

- (void)connection:(NSURLConnection *)connection didFailWithError:(NSError *)error
{
	[UIApplication sharedApplication].networkActivityIndicatorVisible = NO;
}

- (void)connectionDidFinishLoading:(NSURLConnection *)connection
{
	[UIApplication sharedApplication].networkActivityIndicatorVisible = NO;
}


@end
