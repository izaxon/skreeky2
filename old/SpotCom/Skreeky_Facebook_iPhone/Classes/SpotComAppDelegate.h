//
//  SpotComAppDelegate.h
//  SpotCom
//
//  Created by Johan Isaksson on 2009-08-07.
//  Copyright Izaxon AB 2009. All rights reserved.
//

#import <UIKit/UIKit.h>
#import <CoreLocation/CoreLocation.h>

@class SpotComViewController;

@interface SpotComAppDelegate : NSObject <UIApplicationDelegate, CLLocationManagerDelegate> {
    UIWindow *window;
    SpotComViewController *viewController;
	CLLocationManager *locationManager;
}

@property (nonatomic, retain) IBOutlet UIWindow *window;
@property (nonatomic, retain) IBOutlet SpotComViewController *viewController;
@property (nonatomic, retain) CLLocationManager *locationManager;

@end

