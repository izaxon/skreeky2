//
//  InAppPurchaseStoreObserver.h
//  SpotCom
//
//  Created by Johan Isaksson on 2009-12-30.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import <Foundation/Foundation.h>
#import <StoreKit/StoreKit.h>

@protocol IAPStoreObserverDelegate;

@interface InAppPurchaseStoreObserver : NSObject <SKPaymentTransactionObserver> {
	id<IAPStoreObserverDelegate> delegate;
}

- (void) paymentQueue:(SKPaymentQueue *)queue updatedTransactions:(NSArray *)transactions;
- (void) completeTransaction: (SKPaymentTransaction *)transaction;
- (void) restoreTransaction: (SKPaymentTransaction *)transaction;
- (void) failedTransaction: (SKPaymentTransaction *)transaction;

- (void) recordTransaction: (SKPaymentTransaction *)transaction;
- (void) provideContent: (NSString*)productIdentifier;

@property(assign) id<IAPStoreObserverDelegate> delegate;  

@end

@protocol IAPStoreObserverDelegate <NSObject>
@optional 
- (void) recordTransaction: (SKPaymentTransaction *)transaction;
- (void) provideContent: (NSString*)productIdentifier;
- (void) failedTransaction: (SKPaymentTransaction *)transaction;
@end