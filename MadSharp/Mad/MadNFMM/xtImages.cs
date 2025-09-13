using MadSharp.Mad.MadNFMM.Hansen;
using static MadSharp.Mad.MadNFMM.XTImages.Images;
using static MadSharp.Mad.MadNFMM.XTGraphics;
using static MadSharp.Mad.MadNFMM.XTPart2;

namespace MadSharp.Mad.MadNFMM;

public class XTImages
{
    internal static class Images
    {
        internal static IImage Arn;
        internal static IImage Arrows;
        internal static IImage Asd;
        internal static IImage Asu;
        internal static readonly IImage[] Back = new IImage[2];
        internal static readonly IImage[] Bc = new IImage[2];
        internal static readonly IImage[] Bcl = new IImage[2];
        internal static readonly IImage[] Bcr = new IImage[2];
        internal static IImage Bggo;
        internal static IImage Bgmain;
        internal static IImage Bob;
        internal static IImage Bol;
        internal static IImage Bolp;
        internal static IImage Bolps;
        internal static IImage Bols;
        internal static IImage Bor;
        internal static IImage Borp;
        internal static IImage Borps;
        internal static IImage Bors;
        internal static IImage Bot;
        internal static IImage Br;
        internal static IImage Brt;
        internal static IImage Byrd;
        internal static IImage Cancel;
        internal static IImage Carsbg;
        internal static IImage Carsbgc;
        internal static IImage Ccar;
        internal static IImage Cgame;
        internal static IImage Change;
        internal static IImage Chil;
        internal static readonly IImage[] Cntdn = new IImage[4];
        internal static IImage Congrd;
        internal static readonly IImage[] Contin = new IImage[2];
        internal static IImage Crd;
        internal static IImage Disco;
        internal static IImage Dmg;
        internal static readonly IImage[] Dude = new IImage[3];
        internal static IImage Exit;
        internal static IImage Exitgame;
        internal static IImage Fixhoop;
        internal static IImage Flaot;
        internal static IImage Fleximg;
        internal static IImage Gamefinished;
        internal static IImage Gameh;
        internal static IImage Gameov;
        internal static IImage Games;
        internal static IImage Gmc;
        internal static IImage Hello;
        internal static IImage Kenter;
        internal static IImage Km;
        internal static IImage Kn;
        internal static IImage Ks;
        internal static IImage Kv;
        internal static IImage Kx;
        internal static IImage Kz;
        internal static IImage Lanm;
        internal static IImage Lap;
        internal static IImage Loadbar;
        internal static IImage Loadingmusic;
        internal static IImage Login;
        internal static IImage Logocars;
        internal static IImage Logomadbg;
        internal static IImage Logomadnes;
        internal static IImage Logout;
        internal static IImage Mdness;
        internal static IImage Mload;
        internal static readonly IImage[] Next = new IImage[2];
        internal static IImage Nfm;
        internal static IImage Nfmcom;
        internal static IImage Nfmcoms;
        internal static IImage Ntrg;
        internal static readonly IImage[] Ocntdn = new IImage[4];
        internal static IImage Odisco;
        internal static IImage Odmg;
        internal static IImage Oexitgame;
        internal static IImage Oflaot;
        internal static IImage Ogamefinished;
        internal static IImage Ogameh;
        internal static IImage Olap;
        internal static IImage Oloadingmusic;
        internal static IImage Onfmm;
        internal static IImage Opback;
        internal static IImage Opos;
        internal static IImage Opti;
        internal static IImage Opwr;
        internal static readonly IImage[] Orank = new IImage[8];
        internal static IImage Ory;
        internal static IImage Osped;
        internal static readonly IImage[] Ostar = new IImage[2];
        internal static IImage Owas;
        internal static IImage Owgame;
        internal static IImage Oyoulost;
        internal static IImage Oyourwasted;
        internal static IImage Oyouwastedem;
        internal static IImage Oyouwon;
        internal static IImage Paused;
        internal static IImage Pgate;
        internal static IImage Play;
        internal static IImage Pln;
        internal static IImage Pls;
        internal static IImage Plus;
        internal static IImage Pos;
        internal static IImage Pwr;
        internal static IImage Racing;
        internal static IImage Radicalplay;
        internal static readonly IImage[] Rank = new IImage[8];
        internal static IImage Redy;
        internal static IImage Register;
        internal static IImage Roomp;
        internal static IImage Rpro;
        internal static IImage Sarrow;
        internal static IImage Sdets;
        internal static IImage Select;
        internal static IImage Selectcar;
        internal static IImage Sign;
        internal static IImage Space;
        internal static IImage Sped;
        internal static readonly IImage[] Star = new IImage[3];
        internal static IImage Statb;
        internal static IImage Statbo;
        internal static IImage Stg;
        internal static IImage Sts;
        internal static IImage Stunts;
        internal static readonly IImage[] Trackbg = new IImage[2];
        internal static IImage Upgrade;
        internal static IImage Was;
        internal static IImage Wasting;
        internal static IImage Wgame;
        internal static IImage Yac;
        internal static IImage Ycmc;
        internal static IImage Youlost;
        internal static IImage Yourwasted;
        internal static IImage Youwastedem;
        internal static IImage Youwon;
    }

    internal delegate void Accept(byte[] ais);

    internal struct ImageIdentifier
    {
        internal readonly string FileName;
        internal readonly Accept Cons;

        internal ImageIdentifier(string s, Accept c)
        {
            Cons = c;
            FileName = s;
        }
    }

    private static IImage _cbg1, _cbg2;

    internal static readonly ImageIdentifier[] Idts =
    {
        new ImageIdentifier("cars.png", ais => { Carsbg = LoadBimage(ais, 1); }),
        new ImageIdentifier("color.png", ais =>
        {
            _cbg1 = LoadBimage(ais, 0);

            if (_cbg1 != null && _cbg2 != null)
            {                    Makecarsbgc(_cbg1, _cbg2);
            }            }),
        new ImageIdentifier("class.png", ais =>
        {
            _cbg2 = LoadBimage(ais, 0);

            if (_cbg1 != null && _cbg2 != null)
            {                    Makecarsbgc(_cbg1, _cbg2);
            }            }),
        new ImageIdentifier("smokey.png", ais => { Smokeypix(ais); }),
        new ImageIdentifier("1.png", ais => { Orank[0] = Loadimage(ais); }),
        new ImageIdentifier("gameh.png", ais => { Ogameh = Loadimage(ais); }),
        new ImageIdentifier("wgame.png", ais => { Owgame = Loadimage(ais); }),
        new ImageIdentifier("gameov.png", ais => { Gameov = Loadimage(ais); }),
        new ImageIdentifier("lap.png", ais => { Olap = Loadimage(ais); }),
        new ImageIdentifier("paused.png", ais => { Paused = Loadimage(ais); }),
        new ImageIdentifier("select.png", ais => { Select = Loadimage(ais); }),
        new ImageIdentifier("yourwasted.png", ais => { Oyourwasted = Loadimage(ais); }),
        new ImageIdentifier("disco.png", ais => { Odisco = Loadimage(ais); }),
        new ImageIdentifier("youwastedem.png", ais => { Oyouwastedem = Loadimage(ais); }),
        new ImageIdentifier("gamefinished.png", ais => { Ogamefinished = Loadimage(ais); }),
        new ImageIdentifier("exitgame.png", ais => { Oexitgame = Loadimage(ais); }),
        new ImageIdentifier("pgate.png", ais => { Pgate = Loadimage(ais); }),
        new ImageIdentifier("d1.png", ais => { Dude[0] = Loadimage(ais); }),
        new ImageIdentifier("d2.png", ais => { Dude[1] = Loadimage(ais); }),
        new ImageIdentifier("d3.png", ais => { Dude[2] = Loadimage(ais); }),
        new ImageIdentifier("float.png", ais => { Oflaot = Loadimage(ais); }),
        new ImageIdentifier("1c.png", ais => { Ocntdn[1] = Loadimage(ais); }),
        new ImageIdentifier("2c.png", ais => { Ocntdn[2] = Loadimage(ais); }),
        new ImageIdentifier("3c.png", ais => { Ocntdn[3] = Loadimage(ais); }),
        new ImageIdentifier("2.png", ais => { Orank[1] = Loadimage(ais); }),
        new ImageIdentifier("3.png", ais => { Orank[2] = Loadimage(ais); }),
        new ImageIdentifier("4.png", ais => { Orank[3] = Loadimage(ais); }),
        new ImageIdentifier("5.png", ais => { Orank[4] = Loadimage(ais); }),
        new ImageIdentifier("6.png", ais => { Orank[5] = Loadimage(ais); }),
        new ImageIdentifier("7.png", ais => { Orank[6] = Loadimage(ais); }),
        new ImageIdentifier("8.png", ais => { Orank[7] = Loadimage(ais); }),
        new ImageIdentifier("bgmain.jpg", ais => { Bgmain = LoadBimage(ais, 2); }),
        new ImageIdentifier("br.png", ais => { Br = Loadimage(ais); }),
        new ImageIdentifier("loadingmusic.png", ais => { Oloadingmusic = Loadimage(ais); }),
        new ImageIdentifier("radicalplay.png", ais => { Radicalplay = Loadimage(ais); }),
        new ImageIdentifier("back.png", ais =>
        {
            Back[0] = Loadimage(ais);
            Back[1] = Bressed(Back[0]);
        }),
        new ImageIdentifier("continue.png", ais =>
        {
            Contin[0] = Loadimage(ais);
            Contin[1] = Bressed(Contin[0]);
        }),
        new ImageIdentifier("next.png", ais =>
        {
            Next[0] = Loadimage(ais);
            Next[1] = Bressed(Next[0]);
        }),
        new ImageIdentifier("rpro.png", ais => { Rpro = Loadimage(ais); }),
        new ImageIdentifier("selectcar.png", ais => { Selectcar = Loadimage(ais); }),
        new ImageIdentifier("track.jpg", ais =>
        {
            Trackbg[0] = LoadBimage(ais, 3);
            Trackbg[1] = Dodgen(Trackbg[0]);
        }),
        new ImageIdentifier("youlost.png", ais => { Oyoulost = Loadimage(ais); }),
        new ImageIdentifier("youwon.png", ais => { Oyouwon = Loadimage(ais); }),
        new ImageIdentifier("0c.png", ais => { Ocntdn[0] = Loadimage(ais); }),
        new ImageIdentifier("damage.png", ais => { Odmg = Loadimage(ais); }),
        new ImageIdentifier("power.png", ais => { Opwr = Loadimage(ais); }),
        new ImageIdentifier("position.png", ais => { Opos = Loadimage(ais); }),
        new ImageIdentifier("speed.png", ais => { Osped = Loadimage(ais); }),
        new ImageIdentifier("wasted.png", ais => { Owas = Loadimage(ais); }),
        new ImageIdentifier("start1.png", ais => { Ostar[0] = Loadimage(ais); }),
        new ImageIdentifier("start2.png", ais =>
        {
            Ostar[1] = Loadimage(ais);
            Star[2] = Pressed(Ostar[1]);
        }),
        new ImageIdentifier("congrad.png", ais => { Congrd = Loadimage(ais); }),
        new ImageIdentifier("statb.png", ais => { Statb = Loadimage(ais); }),
        new ImageIdentifier("statbo.png", ais => { Statbo = Loadimage(ais); }),
        new ImageIdentifier("madness.png", ais => { Mdness = Loadude(ais); }),
//            new ImageIdentifier("onfmm.png", (ais) => {
//                onfmm = loadude(ais);
//            }),
        new ImageIdentifier("fixhoop.png", ais => { Fixhoop = Loadimage(ais); }),
        new ImageIdentifier("arrow.png", ais => { Sarrow = Loadimage(ais); }),
        new ImageIdentifier("stunts.png", ais => { Stunts = Loadimage(ais); }),
        new ImageIdentifier("racing.png", ais => { Racing = Loadimage(ais); }),
        new ImageIdentifier("wasting.png", ais => { Wasting = Loadimage(ais); }),
        new ImageIdentifier("plus.png", ais => { Plus = Loadimage(ais); }),
        new ImageIdentifier("space.png", ais => { Space = Loadimage(ais); }),
        new ImageIdentifier("arrows.png", ais => { Arrows = Loadimage(ais); }),
        new ImageIdentifier("chil.png", ais => { Chil = Loadimage(ais); }),
        new ImageIdentifier("ory.png", ais => { Ory = Loadimage(ais); }),
        new ImageIdentifier("kz.png", ais => { Kz = Loadimage(ais); }),
        new ImageIdentifier("kx.png", ais => { Kx = Loadimage(ais); }),
        new ImageIdentifier("kv.png", ais => { Kv = Loadimage(ais); }),
        new ImageIdentifier("km.png", ais => { Km = Loadimage(ais); }),
        new ImageIdentifier("kn.png", ais => { Kn = Loadimage(ais); }),
        new ImageIdentifier("ks.png", ais => { Ks = Loadimage(ais); }),
        new ImageIdentifier("kenter.png", ais => { Kenter = Loadimage(ais); }),
        new ImageIdentifier("nfm.png", ais => { Nfm = Loadimage(ais); }),
        new ImageIdentifier("options.png", ais => { Opti = Loadimage(ais); }),
        new ImageIdentifier("opback.png", ais => { Opback = Loadimage(ais); }),
        new ImageIdentifier("logocars.png", ais => { Logocars = Loadimage(ais); }),
        new ImageIdentifier("logomad.png", ais => { Logomadnes = Loadimage(ais); }),
        new ImageIdentifier("logomadbg.jpg", ais => { Logomadbg = Loadimage(ais); }),
        new ImageIdentifier("byrd.png", ais => { Byrd = Loadimage(ais); }),
        new ImageIdentifier("bggo.jpg", ais => { Bggo = Loadimage(ais); }),
        new ImageIdentifier("nfmcoms.png", ais => { Nfmcoms = Loadimage(ais); }),
        new ImageIdentifier("nfmcom.png", ais => { Nfmcom = LoadBimage(ais, 0); }),
        new ImageIdentifier("brit.png", ais => { Brt = Loadimage(ais); }),
        new ImageIdentifier("arn.png", ais => { Arn = Loadimage(ais); }),
        new ImageIdentifier("mload.png", ais => { Mload = Loadimage(ais); }),
        new ImageIdentifier("login.png", ais => { Login = LoadBimage(ais, 0); }),
        new ImageIdentifier("play.png", ais => { Play = LoadBimage(ais, 0); }),
        new ImageIdentifier("cancel.png", ais => { Cancel = LoadBimage(ais, 0); }),
        new ImageIdentifier("register.png", ais => { Register = LoadBimage(ais, 0); }),
        new ImageIdentifier("upgrade.png", ais => { Upgrade = Loadimage(ais); }),
        new ImageIdentifier("sdets.png", ais => { Sdets = LoadBimage(ais, 0); }),
        new ImageIdentifier("bob.png", ais => { Bob = LoadBimage(ais, 1); }),
        new ImageIdentifier("bot.png", ais => { Bot = LoadBimage(ais, 1); }),
        new ImageIdentifier("bol.png", ais => { Bol = LoadBimage(ais, 0); }),
        new ImageIdentifier("bolp.png", ais => { Bolp = LoadBimage(ais, 0); }),
        new ImageIdentifier("bor.png", ais => { Bor = LoadBimage(ais, 0); }),
        new ImageIdentifier("borp.png", ais => { Borp = LoadBimage(ais, 0); }),
        new ImageIdentifier("logout.png", ais => { Logout = LoadBimage(ais, 0); }),
        new ImageIdentifier("change.png", ais => { Change = LoadBimage(ais, 0); }),
        new ImageIdentifier("pln.png", ais => { Pln = LoadBimage(ais, 0); }),
        new ImageIdentifier("bols.png", ais => { Bols = LoadBimage(ais, 0); }),
        new ImageIdentifier("bolps.png", ais => { Bolps = LoadBimage(ais, 0); }),
        new ImageIdentifier("bors.png", ais => { Bors = LoadBimage(ais, 0); }),
        new ImageIdentifier("borps.png", ais => { Borps = LoadBimage(ais, 0); }),
        new ImageIdentifier("games.png", ais => { Games = LoadBimage(ais, 0); }),
        new ImageIdentifier("exit.png", ais => { Exit = LoadBimage(ais, 0); }),
        new ImageIdentifier("roomp.png", ais => { Roomp = LoadBimage(ais, 0); }),
        new ImageIdentifier("ready.png", ais => { Redy = LoadBimage(ais, 0); }),
        new ImageIdentifier("notreg.png", ais => { Ntrg = LoadBimage(ais, 0); }),
        new ImageIdentifier("cgame.png", ais => { Cgame = LoadBimage(ais, 0); }),
        new ImageIdentifier("ccar.png", ais => { Ccar = LoadBimage(ais, 0); }),
        new ImageIdentifier("lanm.png", ais => { Lanm = LoadBimage(ais, 0); }),
        new ImageIdentifier("asu.png", ais => { Asu = Loadimage(ais); }),
        new ImageIdentifier("asd.png", ais => { Asd = Loadimage(ais); }),
        new ImageIdentifier("pls.png", ais => { Pls = LoadBimage(ais, 0); }),
        new ImageIdentifier("sts.png", ais => { Sts = LoadBimage(ais, 0); }),
        new ImageIdentifier("gmc.png", ais => { Gmc = LoadBimage(ais, 0); }),
        new ImageIdentifier("stg.png", ais => { Stg = LoadBimage(ais, 0); }),
        new ImageIdentifier("crd.png", ais => { Crd = LoadBimage(ais, 0); }),
        new ImageIdentifier("bcl.png", ais => { Bcl[0] = Loadimage(ais); }),
        new ImageIdentifier("bcr.png", ais => { Bcr[0] = Loadimage(ais); }),
        new ImageIdentifier("bc.png", ais => { Bc[0] = Loadimage(ais); }),
        new ImageIdentifier("pbcl.png", ais => { Bcl[1] = Loadimage(ais); }),
        new ImageIdentifier("pbcr.png", ais => { Bcr[1] = Loadimage(ais); }),
        new ImageIdentifier("pbc.png", ais => { Bc[1] = Loadimage(ais); }),
        new ImageIdentifier("yac.png", ais => { Yac = Loadimage(ais); }),
        new ImageIdentifier("ycmc.png", ais => { Ycmc = Loadimage(ais); })
    };
}