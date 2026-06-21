#import <AVFoundation/AVFoundation.h>

extern "C" void FlightDreamer_ActivateAudioSession()
{
    AVAudioSession *session = [AVAudioSession sharedInstance];
    [session setCategory:AVAudioSessionCategoryPlayback error:nil];
    [session setActive:YES error:nil];
}
