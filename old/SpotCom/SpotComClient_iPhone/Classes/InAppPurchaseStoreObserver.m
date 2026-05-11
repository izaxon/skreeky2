//
//  InAppPurchaseStoreObserver.m
//  SpotCom
//
//  Created by Johan Isaksson on 2009-12-30.
//  Copyright 2009 Izaxon AB. All rights reserved.
//

#import "InAppPurchaseStoreObserver.h"

@implementation InAppPurchaseStoreObserver

@synthesize delegate;

- (void)paymentQueue:(SKPaymentQueue *)queue updatedTransactions:(NSArray *)transactions
{
    for (SKPaymentTransaction *transaction in transactions)
    {
        switch (transaction.transactionState)
        {
            case SKPaymentTransactionStatePurchased:
                [self completeTransaction:transaction];
                break;
            case SKPaymentTransactionStateFailed:
                [self failedTransaction:transaction];
                break;
            case SKPaymentTransactionStateRestored:
                [self restoreTransaction:transaction];
            default:
                break;
        }
    }
}

- (void) completeTransaction: (SKPaymentTransaction *)transaction
{
	// Your application should implement these two methods.
    [self recordTransaction: transaction];
    [self provideContent: transaction.payment.productIdentifier];
	// Remove the transaction from the payment queue.
    [[SKPaymentQueue defaultQueue] finishTransaction: transaction];
}

- (void) restoreTransaction: (SKPaymentTransaction *)transaction
{
    [self recordTransaction: transaction];
    [self provideContent: transaction.originalTransaction.payment.productIdentifier];
    [[SKPaymentQueue defaultQueue] finishTransaction: transaction];
}

- (void) failedTransaction: (SKPaymentTransaction *)transaction
{
    if (transaction.error.code != SKErrorPaymentCancelled)
    {
        // Optionally, display an error here.
		//NSLog([transaction.error localizedDescription]);
		[delegate failedTransaction:transaction];
    }
    [[SKPaymentQueue defaultQueue] finishTransaction: transaction];
}

- (void) recordTransaction: (SKPaymentTransaction *)transaction
{
	[delegate recordTransaction:transaction];
}

- (void) provideContent: (NSString*)productIdentifier
{
	[delegate provideContent:productIdentifier];
}

@end
