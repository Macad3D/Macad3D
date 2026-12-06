using System;
using System.Collections.Generic;
using System.Reflection;
using Macad.Test.Utils;
using Macad.Window;
using NUnit.Framework;

namespace Macad.Test.App.Utils;

[TestFixture]
public class VersionCheckTests
{
    [Test]
    public void NoLastCheckInfo()
    {
        Assert.That(new VersionCheck().BeginCheckForUpdate(true, null), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LastCheckNotLongTimeAgo()
    {
        var info = new VersionCheckInfo
        {
            OnlineCheck = DateTime.Today.AddDays(-2),
            LocalVersion = LocalVersion,
        };

        Context.Current.SaveLocalSettings("LastVersionCheck", info);

        Assert.That(new VersionCheck().BeginCheckForUpdate(false, null), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LastCheckLongTimeAgo()
    {
        var info = new VersionCheckInfo
        {
            OnlineCheck = DateTime.Today.AddDays(-8),
            LocalVersion = LocalVersion,
        };

        Context.Current.SaveLocalSettings("LastVersionCheck", info);

        Assert.That(new VersionCheck().BeginCheckForUpdate(false, null), Is.True);

        // The second time, it should not check again
        Assert.That(new VersionCheck().BeginCheckForUpdate(false, null), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ForceCheck()
    {
        var info = new VersionCheckInfo
        {
            OnlineCheck = DateTime.Today.AddDays(-2),
            LocalVersion = LocalVersion,
        };

        Context.Current.SaveLocalSettings("LastVersionCheck", info);

        Assert.That(new VersionCheck().BeginCheckForUpdate(true, null), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void NotTheSameVersion()
    {
        var info = new VersionCheckInfo
        {
            OnlineCheck = DateTime.Today.AddDays(-2),
            LocalVersion = "1.0.0.5",
        };

        Context.Current.SaveLocalSettings("LastVersionCheck", info);

        Assert.That(new VersionCheck().BeginCheckForUpdate(true, null), Is.True);

        info = Context.Current.LoadLocalSettings<VersionCheckInfo>("LastVersionCheck");
        Assert.That(info.LocalVersion, Is.EqualTo(LocalVersion));

        // The second time, it should not check again
        Assert.That(new VersionCheck().BeginCheckForUpdate(false, null), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
                
    [Test]
    public void UpdateAvailable()
    {
        var info = new VersionCheckInfo();

        Context.Current.SaveLocalSettings("LastVersionCheck", info);
        var request = new VersionCheckTestRequest("100.1.0.0");

        Assert.That(new VersionCheck().BeginCheckForUpdate(true, request), Is.True);

        info = Context.Current.LoadLocalSettings<VersionCheckInfo>("LastVersionCheck");
        Assert.That(info.UpdateAvailable, Is.True);
        Assert.That(info.UpdateVersion, Is.EqualTo("100.1.0.0"));

        // The second time, it should not check again
        Assert.That(new VersionCheck().BeginCheckForUpdate(false, request), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
                        
    [Test]
    public void NoUpdateAvailable()
    {
        var info = new VersionCheckInfo();

        Context.Current.SaveLocalSettings("LastVersionCheck", info);
        var request = new VersionCheckTestRequest("0.0.1.0");

        Assert.That(new VersionCheck().BeginCheckForUpdate(true, request), Is.True);

        info = Context.Current.LoadLocalSettings<VersionCheckInfo>("LastVersionCheck");
        Assert.That(info.UpdateAvailable, Is.False);
        Assert.That(info.UpdateVersion, Is.EqualTo("0.0.1.0"));

        // The second time, it should not check again
        Assert.That(new VersionCheck().BeginCheckForUpdate(false, request), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UpdateAlreadyDismissed()
    {
        var info = new VersionCheckInfo()
        {
            OnlineCheck = DateTime.Today.AddDays(-100),
            LocalVersion = "1.0.0.4",
            UpdateVersion = "100.1.0.0",
            UpdateAvailable = false
        };
        Context.Current.SaveLocalSettings("LastVersionCheck", info);

        var request = new VersionCheckTestRequest("100.1.0.0");

        Assert.That(new VersionCheck().BeginCheckForUpdate(true, request), Is.True);

        info = Context.Current.LoadLocalSettings<VersionCheckInfo>("LastVersionCheck");
        Assert.That(info.UpdateAvailable, Is.False);

        // The second time, it should not check again
        Assert.That(new VersionCheck().BeginCheckForUpdate(false, request), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Utils

    string LocalVersion => Assembly.GetAssembly(typeof(VersionCheck)).GetName().Version.ToString();

    //--------------------------------------------------------------------------------------------------

    public class VersionCheckTestRequest : IVersionCheckRequest
    {
        readonly Dictionary<string, string> _Dict = new Dictionary<string, string>();

        public VersionCheckTestRequest(string version)
        {
            _Dict["Version"] = version;
            _Dict["Url"] = "http://nowhere";
        }

        public void BeginRequest(Action<Dictionary<string,string>> callback)
        {
            callback.Invoke(_Dict);
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}