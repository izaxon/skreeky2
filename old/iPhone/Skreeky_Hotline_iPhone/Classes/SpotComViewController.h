//
//  SpotComViewController.h
//  SpotCom
//
//  Created by Johan Isaksson on 2009-08-07.
//  Copyright Izaxon AB 2009. All rights reserved.
//

#import <UIKit/UIKit.h>
//#import <StoreKit/SKPaymentQueue.h>
#import <StoreKit/StoreKit.h>
#include "AudioRecorder.h"
#include "SendHttpRequest.h"
#include "InAppPurchaseStoreObserver.h"
#import <MessageUI/MessageUI.h>
#import "FBConnect/FBConnect.h"
#import "iAd/iAd.h"

@interface SpotComViewController : UIViewController <NSStreamDelegate, ADBannerViewDelegate, UIImagePickerControllerDelegate, UINavigationControllerDelegate, UITextFieldDelegate, SKProductsRequestDelegate, IAPStoreObserverDelegate, MFMailComposeViewControllerDelegate, FBSessionDelegate, FBRequestDelegate, FBDialogDelegate> {
	NSInputStream* iStream;
	NSOutputStream* oStream;
	NSMutableData* _data;
	/*NSNumber* */ int bytesRead;
	IBOutlet UILabel* connectedPeers;	// connected users within "my" radius
	IBOutlet UILabel* connectedUsers;   // total number of connected users
	//NSMutableData* receivedData;
	//int audioFileCounter;
	IBOutlet UISwitch* switchGPS;
	IBOutlet UISwitch* switchConnected;
	IBOutlet UISwitch* switchLanguageFilter;
	AQRecorder* recorder;
	NSString* recordedFile;
	IBOutlet UISlider* slider;
	//IBOutlet UITextField* channel;
	double latitude;
	double longitude;
	NSTimer* timer;
	NSTimer* audioLimitTimer;
	IBOutlet UIButton* buttonTalk;
	NSMutableString* channelFilter;
	NSMutableString* SERVER_ADDRESS;
	NSMutableString* SERVICE_URL;
	int SERVER_PORT;
	NSMutableString* USER_ID;
	bool bHeloSent;
	bool editingFilter;
	IBOutlet UIWebView* webBrowser;
	IBOutlet UISegmentedControl* channel;
	IBOutlet UILabel* labelRange;
	bool talkButtonDown;
	SendHttpRequest* httpSender;
	NSString* language;
	NSString* deviceID;
	IBOutlet UIImageView* gpsOn;
	IBOutlet UIImageView* gpsOff;
	IBOutlet UIImageView* connectedOn;
	IBOutlet UIImageView* connectedOff;
	
	IBOutlet UILabel* labelAnyChannel;
	IBOutlet UITextField* textAnyChannel;
	IBOutlet UIButton* buttonInfo;
	IBOutlet UITextField* textAnyChannelTemp;
	IBOutlet UIButton* buttonBuyNow;
	bool featureTextChannel;
	IBOutlet UIButton* buttonInvite;
	
	FBSession* fbSession;
	IBOutlet UIButton* buttonFacebook;
	NSString* facebookID;
	NSMutableArray* facebookFriendIDs;
	bool connectingToFacebook;
	bool bFacebookSent;
	//FBStreamDialog* fbDialog;
	
	IBOutlet UIButton* buttonReplay;
	IBOutlet UIButton* buttonDislike;
	NSString* lastAudioUrl;
	
	IBOutlet UIImageView* photoView;
	IBOutlet UIButton* photoCloseButton;

	IBOutlet UIButton* photoButton;
	bool featurePhoto;
	
	IBOutlet ADBannerView* adView;
	BOOL bannerIsVisible;
	
	//UIImagePickerController* imagePicker;
}

- (IBAction)talk:(id)sender;
- (IBAction)stop:(id)sender;
- (IBAction)connect:(NSString*)urlStr;
- (IBAction)channelEditingEnd:(id)sender;
- (IBAction)settingsChanged:(id)sender;
- (IBAction)filterEditingBegin:(id)sender;
- (IBAction)filterEditingEnd:(id)sender;
- (IBAction)channelChanged:(id)sender;
- (IBAction)info:(id)sender;
- (IBAction)buyNow:(id)sender;
- (IBAction)invite:(id)sender;
- (IBAction)channelFacebook:(id)sender;

- (void)getStreamsToHostNamed:(NSString *)hostName 
						 port:(NSInteger)port 
				  inputStream:(NSInputStream **)inputStreamPtr 
				 outputStream:(NSOutputStream **)outputStreamPtr;
- (void)process:(NSString *)command;
/*
- (void)connection:(NSURLConnection *)connection didReceiveData:(NSData *)data;
- (void)connection:(NSURLConnection *)connection didReceiveResponse:(NSURLResponse *)response;
- (void)connection:(NSURLConnection *)connection didFailWithError:(NSError *)error;
- (void)connectionDidFinishLoading:(NSURLConnection *)connection;
*/
- (BOOL)sendHttpRequest:(NSString*)url:(NSString*)requestXml;

- (IBAction)gotPosition:(double)latitude:(double)longitude;

- (void)timerFireMethod:(NSTimer*)theTimer;
- (void)timerAudioLimitReached:(NSTimer*)theTimer;

- (void)initVariables;
- (IBAction)radiusValueChanged:(id)sender;
- (double)calculateRange:(double)sliderValue;
- (IBAction)switchLanguageFilterChanged:(id)sender;

- (void)initAudio;
- (void)disconnect;

- (void)loadSettings;
- (void)saveSettings;

- (void)updateChannelFilter;
- (void)connect;

- (void)hideTextChannelFeature;
- (void)turnOnTextChannelFeature;
- (void)turnOffTextChannelFeature;
- (void)requestProductData;
- (void)productsRequest:(SKProductsRequest *)request didReceiveResponse:(SKProductsResponse *)response;
- (void)recordTransaction: (SKPaymentTransaction *)transaction;
- (void)provideContent: (NSString*)productIdentifier;
- (void)failedTransaction: (SKPaymentTransaction *)transaction;
- (void)mailComposeController:(MFMailComposeViewController*)controller didFinishWithResult:(MFMailComposeResult)result error:(NSError*)error;

- (void)session:(FBSession*)session didLogin:(FBUID)uid;
- (void)sessionDidNotLogin:(FBSession*)session;
- (void)session:(FBSession*)session willLogout:(FBUID)uid;
- (void)sessionDidLogout:(FBSession*)session;
- (void)connectToFacebook;
- (bool)isOnFacebookChannel;
- (bool)isConnectedToFacebook;
- (void)getFacebookFriends;
- (void)request:(FBRequest*)request didLoad:(id)result; 
- (void)postFacebookWallMessage;
- (void)resetFacebook;

- (IBAction)dislike:(id)sender;
- (IBAction)replay:(id)sender;
- (IBAction)closePhotoView:(id)sender;
- (IBAction)photo:(id)sender;
- (void)imagePickerController:(UIImagePickerController *)picker didFinishPickingMediaWithInfo:(NSDictionary *)info;

- (void)initAdView;
- (BOOL)bannerViewActionShouldBegin:(ADBannerView *)banner willLeaveApplication:(BOOL)willLeave;
- (void)bannerViewDidLoadAd:(ADBannerView *)banner;
- (void)bannerView:(ADBannerView *)banner didFailToReceiveAdWithError:(NSError *)error;

@property (nonatomic, retain) UILabel* connectedPeers;
@property (nonatomic, retain) UILabel* connectedUsers;
@property (nonatomic, retain) UISwitch* switchConnected;
@property (nonatomic, retain) UISwitch* switchGPS;
@property (readonly) AQRecorder *recorder;
@property (nonatomic, retain) UISlider* slider;
@property (nonatomic, retain) UISegmentedControl* channel;
@property (nonatomic, retain) NSTimer* timer;
@property (nonatomic, retain) NSTimer* audioLimitTimer;
@property (nonatomic, retain) UIButton* buttonTalk;
@property (nonatomic, retain) UIWebView* webBrowser;
@property (nonatomic, retain) UILabel* labelRange;
@property (nonatomic, retain) UISwitch* switchLanguageFilter;
@property (nonatomic, retain) UIImageView* gpsOn;
@property (nonatomic, retain) UIImageView* gpsOff;
@property (nonatomic, retain) UIImageView* connectedOn;
@property (nonatomic, retain) UIImageView* connectedOff;
@property (nonatomic, retain) UILabel* labelAnyChannel;
@property (nonatomic, retain) UITextField* textAnyChannel;
@property (nonatomic, retain) UIButton* buttonInfo;
@property (nonatomic, retain) UITextField* textAnyChannelTemp;
@property (nonatomic, retain) UIButton* buttonBuyNow;
@property (nonatomic, retain) UIButton* buttonInvite;
@property (nonatomic, retain) UIButton* buttonFacebook;
@property (nonatomic, retain) UIButton* buttonDislike;
@property (nonatomic, retain) UIButton* buttonReplay;
@property (nonatomic, retain) UIImageView* photoView;
@property (nonatomic, retain) UIButton* photoCloseButton;
@property (nonatomic, retain) UIButton* photoButton;
@property (nonatomic, retain) ADBannerView* adView;
@property (nonatomic, assign) BOOL bannerIsVisible;

@end

