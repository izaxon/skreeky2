//
//  SpotComAppDelegate.m
//  SpotCom
//
//  Created by Johan Isaksson on 2009-08-07.
//  Copyright Izaxon AB 2009. All rights reserved.
//

#import "SpotComAppDelegate.h"
#import "SpotComViewController.h"
#import "InAppPurchaseStoreObserver.h"

@implementation SpotComAppDelegate

@synthesize window;
@synthesize viewController;
@synthesize locationManager;

- (void)applicationDidFinishLaunching:(UIApplication *)application {    
    
    // Override point for customization after app launch    
    [window addSubview:viewController.view];
    [window makeKeyAndVisible];
	
	[viewController initAdView];
	[viewController initVariables];
	
	// TODO: Initiate connection to SpotCom Server...
	[viewController initAudio];
	[viewController connect];
	
	// Setup location manager
	self.locationManager = [[[CLLocationManager alloc] init] autorelease];
	self.locationManager.delegate = self; // Tells the location manager to send updates to this object
	self.locationManager.distanceFilter = kCLDistanceFilterNone; 
	self.locationManager.desiredAccuracy = kCLLocationAccuracyBest; // kCLLocationAccuracyThreeKilometers;
	[locationManager startUpdatingLocation];	

    // Prevent application automatic sleep timer
    application.idleTimerDisabled = YES;
	
	// Setup in-app-purchase
	InAppPurchaseStoreObserver *observer = [[InAppPurchaseStoreObserver alloc] init];
	[observer setDelegate:viewController];
	[[SKPaymentQueue defaultQueue] addTransactionObserver:observer];
	[viewController requestProductData];
}


- (void)applicationWillTerminate:(UIApplication *)application
{
	[viewController saveSettings];
}

- (void)dealloc {
    [viewController release];
    [window release];
    [super dealloc];
}

// Location manager members
- (void)locationManager: (CLLocationManager *)manager didUpdateToLocation: (CLLocation *)newLocation fromLocation:(CLLocation *)oldLocation
{
//#if 0 // TODO: change to 1 at release	
	if (signbit(newLocation.horizontalAccuracy) || signbit(newLocation.verticalAccuracy)) 
	{
		return;
	}
//#endif	
	[viewController gotPosition:newLocation.coordinate.latitude:newLocation.coordinate.longitude];
}

- (void)locationManager: (CLLocationManager *)manager didFailWithError: (NSError *)error
{
	//printf(”\nerror”);
}

@end
