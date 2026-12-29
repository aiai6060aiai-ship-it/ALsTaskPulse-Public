// SPDX-License-Identifier: MPL-2.0
using System.Windows.Media;

namespace ALsTaskPulse;

internal enum Axis { Content,Width,Height,Slide,Badge }

// Closed-form solution of x'' + 2*d*x' + (d*d + w*w)*(x-target) = 0.
// Changing the destination keeps both the current position and the momentum.
internal struct DockSpring
{
    private double position,velocity,limit,unit;
    private bool increasing;
    public double Target {get;private set;}
    public readonly bool Open=>Target==1;
    public readonly bool Moving=>velocity!=0||position!=Target;
    private readonly bool Beyond=>limit>0&&(increasing?position>Target:position<Target);
    public readonly double Position=>Beyond?Target+limit*Math.Tanh((position-Target)/limit):position;
    public readonly double Velocity=>Beyond?velocity*(1-Math.Pow(Math.Tanh((position-Target)/limit),2)):velocity;
    public void Aim(bool open,bool animate)=>Aim(open?1d:0d,animate);
    public void Translate(double distance){position+=distance;Target+=distance;}
    public void Aim(double target,bool animate,double maxBounce=0)
    {
        if(animate&&Target==target)return;
        // Retarget from the visible state, including the derivative of the
        // soft limit. Even reversing at the peak of a long list stays continuous.
        (position,velocity)=animate?(Position,Velocity):(target,0);
        Target=target;limit=maxBounce;
        increasing=target>position;
        unit=Math.Clamp(Math.Abs(target-position),1,128);
    }
    public void Advance(double seconds,MotionPreset effect,Axis axis=Axis.Content)
    {
        if(!Moving||seconds<=0)return;
        bool slide=axis is Axis.Slide or Axis.Badge;
        (double damping,double frequency)=effect switch
        {
            // On a 42 DIP badge the long card's gentlest landings would be
            // sub-pixel. Give them a small, visible return to the edge.
            MotionPreset.Silk when axis==Axis.Badge=>(15.2,15.4),
            MotionPreset.Pixel when axis==Axis.Badge=>(16.5,16.8),
            // A whole travelling card needs a small, soft landing even in
            // Silk. Limit Jelly's second swing on the way back to rest.
            MotionPreset.Silk when slide=>(18.6,13.2),
            MotionPreset.Jelly when slide=>(14.5,18.9),
            MotionPreset.Ripple when slide=>(15.4,13.6),
            // Notifications keep their full-size, offscreen slide. The dock
            // and task rows use the same two responses as the O/P prototypes.
            MotionPreset.Pixel when slide=>(17.8,14.4),
            MotionPreset.Funnel when slide=>(14.3,15.5),
            MotionPreset.ArcLift when slide=>(17.6,14.4),
            MotionPreset.GlidePlane when slide=>(16.4,14.1),
            MotionPreset.PulseBanner when slide=>(17.2,15.4),
            MotionPreset.QuarterTurn when slide=>(16.9,14.7),
            // One reversible stroke controls both dimensions. Task changes
            // retain the independent, faster response from the preview.
            MotionPreset.ArcLift=>axis==Axis.Content?(13.5,3.26):(6.11,3.83),
            MotionPreset.GlidePlane=>axis==Axis.Content?(12.92,4.6):(5.78,3.78),
            MotionPreset.PulseBanner=>axis==Axis.Content?(13.31,3.26):(5.48,3.39),
            MotionPreset.QuarterTurn=>axis==Axis.Content?(12.9,3.6):(5.22,3.32),
            MotionPreset.Pixel=>axis==Axis.Content?(12.6,6.5):(10.1,4.8),
            MotionPreset.Funnel=>axis==Axis.Content?(14.3,15.5):(8.8,4.8),
            MotionPreset.Silk=>(axis switch
            {
                Axis.Width=>increasing?29d:16d,
                Axis.Height=>increasing?14d:31d,
                _=>15d
            },0d),
            MotionPreset.Jelly=>axis switch
            {
                Axis.Width=>(10.9,23.8),
                Axis.Height=>(11.7,19.7),
                _=>(11.3,22.4)
            },
            MotionPreset.Ripple=>axis switch
            {
                Axis.Width=>(15.4,13.6),
                Axis.Height=>(15.2,15.9),
                _=>(14d,14.1)
            },
            _=>throw new ArgumentOutOfRangeException(nameof(effect))
        };
        Integrate(seconds,damping,frequency);
    }
    internal void Follow(double goal,double dt)
    {
        Aim(goal,true);
        if(Moving)Integrate(dt,48,0);
    }
    // Only the two dimensions of the Silk drawer need a finite travel time.
    // Keep this state out of the springs used by every task row and toast.
    internal struct Glide
    {
        private double elapsed,brake,duration,origin,speed;
        public void Start(DockSpring axis,double seconds)
        {
            elapsed=brake=0;
            origin=axis.Position;
            speed=axis.Velocity;
            double delta=axis.Target-origin;
            // When the pointer turns around, decelerate in the old direction
            // first. Limit the braking distance to the remaining clearance.
            if(delta*speed<0)
            {
                double room=speed>0?1-origin:origin;
                brake=Math.Clamp(2*room/Math.Abs(speed),0,.042);
            }
            double distance=Math.Abs(delta-speed*brake*.5);
            duration=seconds*Math.Sqrt(distance);
            if(delta*speed>0)duration=Math.Min(duration,2.5*distance/Math.Abs(speed));
        }
        public void Advance(ref DockSpring axis,double seconds)
        {
            if(!axis.Moving||seconds<=0)return;
            elapsed+=seconds;
            if(elapsed<brake)
            {
                axis.position=origin+speed*elapsed*(1-.5*elapsed/brake);
                axis.velocity=speed*(1-elapsed/brake);
                return;
            }
            if(elapsed>=brake+duration){axis.Aim(axis.Target,false);return;}
            double t=(elapsed-brake)/duration,u=1-t;
            double from=origin+speed*brake*.5;
            double travel=axis.Target-from;
            double v=brake>0?0:speed;
            axis.position=from+travel*t*t*(3-2*t)+v*duration*t*u*u;
            axis.velocity=6*travel*t*u/duration+v*u*(1-3*t);
        }
    }
    private void Integrate(double seconds,double damping,double frequency)
    {
        double offset=position-Target;
        double q=velocity+damping*offset;
        double attenuation=Math.Exp(-damping*seconds);
        double next;
        if(frequency==0)
        {
            next=attenuation*(offset+q*seconds);
            velocity=attenuation*q-damping*next;
        }
        else
        {
            var (sin,cos)=Math.SinCos(frequency*seconds);
            next=attenuation*(offset*cos+q/frequency*sin);
            velocity=attenuation*(q*cos-offset*frequency*sin)-damping*next;
        }
        position=Target+next;
        if(Math.Abs(next)<.00085*unit&&Math.Abs(velocity)<.055*unit)Aim(Target,false);
    }
}

// The desktop dock and settings preview share the same reveal and ripple.
internal sealed class RevealMotion
{
    private DockSpring spring,vertical;
    private DockSpring.Glide widthGlide,heightGlide;
    private bool trailing;
    public readonly DockSpring[] Wave=new DockSpring[7];
    public MotionPreset Preset {get;private set;}=Settings.DefaultAnimation;
    public bool Moving=>spring.Moving||vertical.Moving||trailing;
    public double Progress=>spring.Position;
    public double Vertical=>vertical.Position;
    public double Velocity=>spring.Velocity;
    public bool Open=>spring.Open;
    public void Aim(bool open,bool animate,MotionPreset preset,double heightTravel=0)
    {
        bool changed=preset!=Preset;
        bool redirect=changed||Open!=open;
        Preset=preset;
        spring.Aim(open,animate);vertical.Aim(open,animate);
        if(animate&&redirect&&preset==MotionPreset.Silk)
        {
            // Spread the fast axis over more frames on taller lists. An
            // in-flight content refresh must never restart the trajectory.
            double tall=Smooth(100,750,heightTravel);
            widthGlide.Start(spring,open?.285+.055*tall:.345+.135*tall);
            heightGlide.Start(vertical,open?.350+.160*tall:.280+.155*tall);
        }
        if(animate&&!changed)return;
        trailing=false;
        for(int j=0;j<Wave.Length;j++)Wave[j].Aim(Progress,false);
    }
    public void Advance(double dt)
    {
        if(!Moving)return;
        if(Preset==MotionPreset.Silk)
        {
            widthGlide.Advance(ref spring,dt);
            heightGlide.Advance(ref vertical,dt);
            return;
        }
        int n=Preset==MotionPreset.Ripple?Math.Max(1,(int)Math.Ceiling(dt*240)):1;
        double step=dt/n;
        for(int i=0;i<n;i++)
        {
            spring.Advance(step,Preset,Axis.Width);
            vertical.Advance(step,Preset,Axis.Height);
            if(Preset.Continuous()&&(Open?Progress>=.96&&Velocity>=0:Progress<=.004&&Velocity<=0))
            {
                Aim(Open,false,Preset);
                return;
            }
            // O and P are fully flat at 98% and show only the handle below
            // 2.6%. Release the frame subscription once no pixels can change.
            if(Preset is MotionPreset.Pixel or MotionPreset.Funnel&&
                (Open?Progress>=.98&&Velocity>=0:Progress<=.026&&Velocity<=0))
            {
                Aim(Open,false,Preset);
                return;
            }
            if(Preset!=MotionPreset.Ripple)continue;
            trailing=false;
            double lead=spring.Position;
            for(int j=0;j<Wave.Length;j++)
            {
                Wave[j].Follow(lead,step);
                trailing|=Wave[j].Moving;
                lead=Wave[j].Position;
            }
        }
    }

    public static double Smooth(double lo,double hi,double x)
    {
        double k=Math.Clamp((x-lo)/(hi-lo),0,1);
        return k*k*(3-2*k);
    }
    public static double BadgeOpacity(double progress)=>1-Smooth(.045,.30,progress);
    // Keep the rebound in logical pixels so a full-height list can't bounce
    // out of the work area. The derivative is continuous at either endpoint.
    public static double Stretch(double p,double length,double squeeze,double bounce)
    {
        if(length<=0)return Math.Clamp(p,0,1);
        if(p<0)return squeeze*Math.Tanh(p*length/squeeze)/length;
        if(p>1)return 1+bounce*Math.Tanh((p-1)*length/bounce)/length;
        return p;
    }
}

internal struct FrameClock
{
    private long started;
    private TimeSpan? lastFrame;
    private double deferred;
    public void Start(){started=Stopwatch.GetTimestamp();lastFrame=null;deferred=0;}
    internal double SpreadDelay(double seconds,int hz)
    {
        // WPF sometimes follows a late present with two double steps. Spend
        // at most a quarter of an extra refresh on each recovery frame.
        // Bound the backlog too, so sustained low FPS cannot slow the glide.
        if(hz<=0){deferred=0;return seconds;}
        if(seconds<=0)return 0;
        double due=seconds+deferred;
        deferred=Math.Clamp(due-1.25/hz,0,2d/hz);
        return due-deferred;
    }
    public bool Step(EventArgs args,double rate,out double dt,int smoothHz=0)
    {
        // WPF may notify more than once for one composition timestamp.
        var stamp=((RenderingEventArgs)args).RenderingTime;
        dt=0;
        if(stamp==lastFrame)return false;
        double delta=lastFrame is {} prior?(stamp-prior).TotalSeconds:
            Math.Min(Stopwatch.GetElapsedTime(started).TotalSeconds,1d/60);
        lastFrame=stamp;
        dt=SpreadDelay(Math.Clamp(delta,0,.035),smoothHz)*rate;
        return true;
    }
}
