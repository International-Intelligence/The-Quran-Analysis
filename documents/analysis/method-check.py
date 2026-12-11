# Tests every fixed counting method against Khalifa's claims. Run: python -X utf8 documents/analysis/method-check.py
import re,sys,itertools,os
sys.set_int_max_str_digits(0)
def load(f): return [(int(a),int(b),c) for a,b,c in (l.rstrip('\n').split('|',2) for l in open(f,encoding='utf-8-sig') if l[:1].isdigit())]
def norm(w):
    w=re.sub('[\u064b-\u065f\u0670\u06d6-\u06ed\u0640]','',w).translate(str.maketrans('أإآٱ','اااا'))
    return w.replace('ىء','يء')
# The Quran text comes from the app repository only: ../The Quran/resources/Quran next to this repository,
# or the folder named by QURAN_SOURCE. No local copy is kept; a missing file stops the script.
REPO=os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..'))
QURAN_DIR=os.environ.get('QURAN_SOURCE') or os.path.normpath(os.path.join(REPO,'..','The Quran','resources','Quran'))
def quran_path(name):
    p=os.path.join(QURAN_DIR,name)
    if not os.path.exists(p): sys.exit("Quran source not found: "+p+"\nCheck out the app repository next to this one, or set QURAN_SOURCE to its resources/Quran folder.")
    return p
FILES={f:load(quran_path(f)) for f in ['quran_simple.txt','quran.txt']}
INIT=[2,3,7,10,11,12,13,14,15,19,20,26,27,28,29,30,31,32,36,38,40,41,42,43,44,45,46,50,68]
def sin769(s,v,t): return re.sub('ص(?=[ً-ْ]*ۜ)','س',t) if (s,v)==(7,69) else t
def words(t):
    for raw in t.split():
        w=norm(raw)
        if not w: continue
        # Uthmanic spelling: qala is written with a dagger alef and is not qul; salat is written with waw.
        if re.search('قَ?ٰل',raw): w=w.replace('قل','قال')
        yield w.replace('صلوة','صلاة')
def evaluate(fname,bism,cut,ta,wide,nun,abil,sin):
    src=[(s,v,sin769(s,v,t) if sin else t) for s,v,t in FILES[fname] if (bism or v>0) and not(cut and s==9 and v in(128,129))]
    R=[(s,v,norm(t)) for s,v,t in src]
    sura={}
    for s,v,t in R: sura.setdefault(s,[]).append((v,t))
    L=lambda t:len(re.sub('[^\u0621-\u064a]','',t))
    def c(s,ch): return sum(t.count(k) for v,t in sura[s] for k in ch)
    H=lambda s:c(s,'ه')+(c(s,'ة') if ta else 0)
    Y=lambda s:c(s,'يىئ'); A=lambda s:c(s,'ا')
    num=[(s,v,t) for s,v,t in R if v>0]
    occ=[(s,v,w) for s,v,t in src for w in words(t)]
    def isg(w):
        if not w.endswith('لله') or any(x in w for x in('خلل','ضلل','ظلل')): return False
        if w=='ابالله': return abil
        return wide or w not in('تالله','وتالله')
    god=[(s,v) for s,v,w in occ if isg(w)]
    first5=[w for v,t in sura[96] if 1<=v<=5 for w in t.split()]
    vc={}
    for s,v,t in num: vc[s]=vc.get(s,0)+1
    S=range(1,115); seq=lambda s:''.join(map(str,range(1,vc[s]+1))); sm=lambda s:vc[s]*(vc[s]+1)//2
    tv=sum(vc.values()); tsm=sum(map(sm,S))
    N=[''.join(str(vc[s])+seq(s) for s in S),''.join(seq(s)+str(vc[s]) for s in S)+str(tv),''.join(seq(s)+str(s)+str(vc[s]) for s in S)+str(tv),''.join(str(vc[s])+seq(s)+str(s) for s in S)+str(tv),''.join(seq(s)+str(sm(s)) for s in S),''.join(str(sm(s))+seq(s) for s in S),''.join(seq(s)+str(sm(s)) for s in reversed(S)),f'{tsm}{tv}114'+''.join(f'{s}{vc[s]}' for s in S),f'{tsm}{tv}114'+''.join(f'{vc[s]}{s}' for s in S),''.join(str(sm(s)) for s in S)+str(tsm),f'114{tv}'+''.join(f'{s}{sm(s)}' for s in S),f'114{tv}{tsm}'+''.join(str(s)+seq(s) for s in S),f'{tv}'+''.join(str(vc[s]) for s in S)+str(tv),f'{tv}114'+''.join(seq(s) for s in S)+f'{tv}114',''.join(seq(s)+str(s+vc[s]) for s in S)]
    W=lambda *f:sum(w in f for _,_,w in occ)
    sal=[(s,v) for s,v,w in occ if 'صلاة' in w]
    r={}
    r['basmala 19 letters']=L(norm(next(t for s,v,t in FILES[fname] if s==1 and v==1)))==19
    r['6346 verses']=len(R)==6346
    r['96:1-5 19 words']=len(first5)==19
    r['96:1-5 76 letters']=sum(map(L,first5))==76
    r['sura96 304 letters']=sum(L(t) for v,t in sura[96])==304
    r['sura110 19 words']=sum(len(t.split()) for v,t in sura[110])==19
    r['110:1 19 letters']=L(dict(sura[110])[1])==19
    r['Q 57+57']=c(42,'ق')==57 and c(50,'ق')==57
    r['Nun 133']=c(68,'ن')+(1 if nun else 0)==133
    r['Saad 152']=c(7,'ص')+c(19,'ص')+c(38,'ص')==152
    r['HM 2147']=sum(c(s,'ح')+c(s,'م') for s in range(40,47))==2147
    r['ASQ 209']=c(42,'ع')+c(42,'س')+c(42,'ق')==209
    r['ALM six totals']=[A(s)+c(s,'ل')+c(s,'م') for s in(2,3,29,30,31,32)]==[9899,5662,1672,1254,817,570]
    r['ALR five totals']=[A(s)+c(s,'ل')+c(s,'ر') for s in(10,11,12,14,15)]==[2489,2489,2375,1197,912]
    r['ALMR 1482']=A(13)+c(13,'ل')+c(13,'م')+c(13,'ر')==1482
    r['ALMS 5320']=A(7)+c(7,'ل')+c(7,'م')+c(7,'ص')==5320
    r['KHYAS 798']=c(19,'ك')+H(19)+Y(19)+c(19,'ع')+c(19,'ص')==798
    r['THSM 1767']=H(19)+H(20)+sum(c(s,'ط') for s in(20,26,27,28))+sum(c(s,'س') for s in(26,27,28))+sum(c(s,'م') for s in(26,28))==1767
    r['YS 285']=Y(36)+c(36,'س')==285
    r['ism 19']=W('اسم','اسمه')==19
    r['Allah 2698']=len(god)==2698
    r['Rahman 57']=W('الرحمن','للرحمن','بالرحمن')==57
    r['Raheem 114']=sum('رحيم' in w for _,_,w in occ)==114
    r['God verse sum 118123']=sum(v for s,v in set(god))==118123
    r['God to end sura9 1273']=sum(s<=9 for s,v in god)==1273
    r['God 2:1-68:1 2641']=sum((2,1)<=g<=(68,1) for g in god)==2641
    r['qul=qalu=332']=W('قل','وقل','فقل')==332 and sum('قالوا' in w for _,_,w in occ)==332
    r['salat 67']=len(sal)==67
    r['salat sum 4674']=sum(s+v for s,v in sal)==4674
    r['verses 2:1-68:1 5263']=sum((2,1)<=(s,v)<=(68,1) for s,v,t in R)==5263
    r['Q in verses 19: 76']=sum(t.count('ق') for s,v,t in R if v==19)==76
    r['sura+verse sums 346199']=6555+tv+tsm==346199
    r['15 long numbers']=all(int(x)%19==0 for x in N)
    return r
axes=[('file',list(FILES)),('Bismillahs counted',[True,False]),('9:128-129 removed',[False,True]),('ta marbuta counted as ha',[True,False]),('oath forms of Allah counted',[True,False]),('nun spelled out',[True,False]),('abillah 9:65 counted',[True,False]),('7:69 read with sin',[True,False])]
M=list(itertools.product(*[a[1] for a in axes]))
res={m:evaluate(*m) for m in M}
keys=list(res[M[0]])
hit=[k for k in keys if any(res[m][k] for m in M)]
sc={m:sum(res[m].values()) for m in M}
print('claims',len(keys),'methods',len(M))
print('reproduce under at least one method',len(hit))
print('never:',[k for k in keys if k not in hit])
print('best single method',max(sc.values()),'worst',min(sc.values()))
for m in M:
    if sc[m]==max(sc.values()): print('  best:',dict(zip([a[0] for a in axes],m)))
for name,m in [('simple file as is, all verses, Bismillahs counted',('quran_simple.txt',True,False,False,True,False,True,False)),('simple file as is, numbered verses only',('quran_simple.txt',False,False,False,True,False,True,False)),('uthmanic file as is, all verses, Bismillahs counted',('quran.txt',True,False,False,True,False,True,False)),('uthmanic file as is, numbered verses only',('quran.txt',False,False,False,True,False,True,False))]:
    print(name,sc[m])
print('claim | methods that succeed | settings every successful method shares')
for k in hit:
    ok=[m for m in M if res[m][k]]
    req={axes[i][0]:ok[0][i] for i in range(len(axes)) if len({m[i] for m in ok})==1}
    print(k,'|',len(ok),'|',req)

# ── The book's fixed method: quran_simple.txt unaltered, numbered verses, 9:128-129 kept,
# letters as written, one word rule for every word: the word itself, singular, with attached
# particles, the article and the accusative alif; no pronoun suffixes, duals or plurals.
BOOK=[(s,v,norm(t)) for s,v,t in FILES['quran_simple.txt'] if v>0]
def word_hits(stem, extra=()):
    rx=re.compile('^[وف]?(?:ب|ك|ل|ال|بال|كال|لل)?(?:'+stem+')ا?$')
    return [(s,v,w) for s,v,t in BOOK for w in t.split() if (rx.match(w) or w in extra) and w!='رحمنا']
print('\nbook method, word rule applied to every word')
for name,claim,hits in [
    ('ism',19,word_hits('اسم',('بسم',))),
    ('God',2699,word_hits('الله',('لله','ولله','فلله','تالله','وتالله','ابالله','اللهم'))),
    ('rahman',57,word_hits('رحمن')),
    ('rahim',114,word_hits('رحيم')),
    ('salat',67,word_hits('صلاة')),
    ('yawm',365,word_hits('يوم')),
    ('ayyam',30,word_hits('ايام')),
    ('shahr',12,word_hits('شهر')),
    ('shay',190,word_hits('شي[ءئ]'))]:
    forms={}
    for _,_,w in hits: forms[w]=forms.get(w,0)+1
    print(name,len(hits),'claimed',claim,forms)
    if name=='God':
        print('  to end of sura 9',sum(s<=9 for s,v,w in hits),'2:1-68:1',sum((2,1)<=(s,v)<=(68,1) for s,v,w in hits),'verse sum',sum(v for s,v in {(s,v) for s,v,w in hits}))

# Which single occurrence of the name, left out with both verses of sura 9 kept, gives Khalifa's four God figures?
isg=lambda w:w.endswith('لله') and not any(x in w for x in('خلل','ضلل','ظلل'))
G=[(s,v,w) for s,v,t in BOOK for w in t.split() if isg(w)]
def figures(g):
    return (len(g),sum(s<=9 for s,v,w in g),sum((2,1)<=(s,v)<=(68,1) for s,v,w in g),sum(v for s,v in {(s,v) for s,v,w in g}))
print(chr(10)+'full text',figures(G))
print('single deletions giving 2698/1273/2641/118123:',sorted({(G[i][0],G[i][1],G[i][2]) for i in range(len(G)) if figures(G[:i]+G[i+1:])==(2698,1273,2641,118123)}))
