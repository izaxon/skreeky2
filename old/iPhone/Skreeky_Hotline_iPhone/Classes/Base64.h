//
//  Base64.h
//  SpotCom
//
//  Created by Johan Isaksson on 2009-08-09.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import <Foundation/Foundation.h>


@interface Base64 : NSObject {
}

+ (void) initialize;
+ (NSString*) encode:(const uint8_t*) input length:(NSInteger) length;

@end
