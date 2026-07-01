import json, random, statistics
from pathlib import Path

RULES=['valid','complete','key','dibo','sotka','red','postuk']

def case(r):
    return {
      'valid': r.random()>=.18,
      'complete': r.random()>=.22,
      'key': r.random()>=.28,
      'dibo': r.random()>=.16,
      'sotka': r.random()<.35,
      'red': r.random()>=.30,
      'postuk': r.random()>=.45,
    }

def simulate(seed, skill=.78, duration=18):
    r=random.Random(seed)
    active=['valid','complete','key']
    processed=correct=errors=0
    money=300
    postuk=72
    teamwork=50
    incidents=0
    phase_rules={4:1,9:1,14:1}
    for i in range(duration):
        if i in phase_rules:
            options=[x for x in RULES if x not in active]
            if options: active.append(r.choice(options))
        c=case(r)
        accepted=all(c[x] for x in active)
        player_correct=r.random()<skill
        decision=accepted if player_correct else not accepted
        ok=(decision==accepted)
        processed+=1
        if ok:
            correct+=1;money+=15;teamwork=min(100,teamwork+3)
        else:
            errors+=1;money-=20;postuk=max(0,postuk-8);teamwork=max(0,teamwork-7)
        postuk=max(0,postuk-r.choice([0,1,1,1,2]))
        if i>0 and i%5==0:
            incidents+=1
            response=r.choices(['isolate','postuk','nothing'],[.45,.4,.15])[0]
            if response=='isolate':money-=20
            elif response=='postuk':postuk=min(120,postuk+15)
            else:postuk=max(0,postuk-12);errors+=1
        if postuk<=0:break
    acc=correct/max(1,processed)
    grade='В комплекте' if acc>=.9 and postuk>=45 else ('Плюс-минус' if acc>=.7 else 'Нет, отказано')
    return dict(processed=processed,correct=correct,errors=errors,money=money,postuk=postuk,teamwork=teamwork,incidents=incidents,accuracy=acc,grade=grade)

runs=[]
for skill in [.55,.7,.78,.9]:
    vals=[simulate(10000+i,skill) for i in range(1000)]
    runs.append({
      'skill':skill,
      'mean_accuracy':round(statistics.mean(v['accuracy'] for v in vals),3),
      'mean_money':round(statistics.mean(v['money'] for v in vals),1),
      'mean_postuk':round(statistics.mean(v['postuk'] for v in vals),1),
      'mean_errors':round(statistics.mean(v['errors'] for v in vals),2),
      'completion_rate':round(sum(v['processed']==18 for v in vals)/len(vals),3),
      'grade_distribution':{g:sum(v['grade']==g for v in vals) for g in ['В комплекте','Плюс-минус','Нет, отказано']}
    })
report={'version':'0.7','runs_per_skill':1000,'results':runs,'interpretation':[
 'Игрок с точностью около 55% должен почти всегда получать отрицательный аудит.',
 'Игрок с точностью около 70–78% должен чаще получать «Плюс-минус», сохраняя шанс на провал из-за Постука.',
 'Игрок с точностью около 90% должен регулярно получать «В комплекте», но не гарантированно при неудачных кризисах.'
]}
out=Path('/mnt/data/VBMG_VKOMPLEKTE_V07/BALANCE_REPORT_07.json')
out.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
print(json.dumps(report,ensure_ascii=False,indent=2))
