using System;
using System.Collections.Generic;
using System.Text;
using TwitterClone.Domain.Entities;

namespace TwetterClone.Test
{
    public class Class10Test
    {
        public void Run()
        {
            var tweet = new Tweet("This is my first Tweet");

            tweet.AddContent("This is my first Tweet");
            I_Likable likableTweet = new Tweet("This is my first Tweet");
            Console.WriteLine(likableTweet.CanBeLiked());
        }
    }
}
