import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-landing',
  imports: [RouterLink],
  template: `
    <header class="top">
      <div class="wrap bar">
        <span class="brand">MedLink</span>
        <nav class="links">
          <a href="#features">المميزات</a>
          <a href="#how">إزاي بتشتغل</a>
          <a href="#trust">الأمان</a>
          <a routerLink="/login" class="btn btn-sm">تسجيل الدخول</a>
        </nav>
      </div>
    </header>

    <section class="hero">
      <div class="wrap">
        <h1>ملفك الطبي في مكان واحد،<br />جاهز وقت ما تحتاجه</h1>
        <p class="lead">
          منصة موحّدة بتجمّع التاريخ المرضي لكل مريض مربوط برقمه القومي، عشان أي دكتور في أي
          مستشفى يعرف المعلومات الأساسية فوراً في الطوارئ، من غير ما يضيّع وقت في الأسئلة.
        </p>
        <div class="cta">
          <a routerLink="/login" class="btn">تسجيل الدخول</a>
          <a routerLink="/activate" class="btn btn-secondary">أول مرة؟ فعّل حسابك</a>
        </div>
      </div>
    </section>

    <section class="problem">
      <div class="wrap">
        <h2>المشكلة اللي بنحلّها</h2>
        <p>
          مريض بيوصل الطوارئ فاقد الوعي. الدكتور مش عارف: هل عنده سكر؟ حساسية من دواء؟ بياخد
          مسيّل للدم؟ عمل عمليات قبل كده؟ كل دقيقة في الأسئلة دي ممكن تفرق. MedLink بيخلّي الإجابة
          قدام الدكتور في ثواني.
        </p>
      </div>
    </section>

    <section id="features" class="section">
      <div class="wrap">
        <h2>المميزات</h2>
        <div class="grid">
          @for (f of features; track f.title) {
            <div class="feature">
              <div class="icon">
                <svg viewBox="0 0 24 24"><path [attr.d]="f.icon" /></svg>
              </div>
              <h3>{{ f.title }}</h3>
              <p>{{ f.text }}</p>
            </div>
          }
        </div>
      </div>
    </section>

    <section id="how" class="section alt">
      <div class="wrap">
        <h2>إزاي بتشتغل؟</h2>
        <div class="steps">
          @for (s of steps; track s.title; let i = $index) {
            <div class="step">
              <div class="num">{{ i + 1 }}</div>
              <h3>{{ s.title }}</h3>
              <p>{{ s.text }}</p>
            </div>
          }
        </div>
      </div>
    </section>

    <section class="section">
      <div class="wrap">
        <h2>لكل دور شاشته وصلاحياته</h2>
        <div class="roles">
          @for (r of roles; track r.name) {
            <div class="role">
              <h3>{{ r.name }}</h3>
              <p>{{ r.text }}</p>
            </div>
          }
        </div>
      </div>
    </section>

    <section id="trust" class="section alt">
      <div class="wrap">
        <h2>الأمان والخصوصية</h2>
        <ul class="trust">
          @for (t of trust; track t) {
            <li>{{ t }}</li>
          }
        </ul>
      </div>
    </section>

    <section class="final">
      <div class="wrap">
        <h2>جاهز تبدأ؟</h2>
        <a routerLink="/login" class="btn">تسجيل الدخول</a>
      </div>
    </section>

    <footer class="foot">
      <div class="wrap">MedLink / elsayed ali</div>
    </footer>
  `,
  styles: `
    :host { display: block; }
    .wrap { max-width: 1080px; margin: 0 auto; padding: 0 1.2rem; }

    .top { background: var(--surface); border-bottom: 1px solid var(--border); position: sticky; top: 0; z-index: 20; }
    .bar { display: flex; justify-content: space-between; align-items: center; padding-top: 0.8rem; padding-bottom: 0.8rem; }
    .brand { font-weight: 700; font-size: 1.3rem; color: var(--primary); }
    .links { display: flex; align-items: center; gap: 1.2rem; }
    .links a:not(.btn) { color: var(--muted); text-decoration: none; font-weight: 600; }
    .links a:not(.btn):hover { color: var(--primary); }

    .hero { background: linear-gradient(135deg, var(--primary), var(--primary-dark)); color: #fff; padding: 4.5rem 0; text-align: center; }
    .hero h1 { font-size: clamp(1.8rem, 5vw, 2.8rem); margin-bottom: 1rem; }
    .lead { max-width: 720px; margin: 0 auto 1.8rem; opacity: 0.95; font-size: 1.1rem; }
    .cta { display: flex; gap: 0.8rem; justify-content: center; flex-wrap: wrap; }
    .hero .btn { background: #fff; color: var(--primary); }
    .hero .btn:hover { background: var(--primary-soft); }
    .hero .btn-secondary { background: rgba(255, 255, 255, 0.15); color: #fff; }
    .hero .btn-secondary:hover { background: rgba(255, 255, 255, 0.28); }

    .problem { padding: 3rem 0; text-align: center; background: var(--danger-soft); }
    .problem p { max-width: 760px; margin: 0 auto; font-size: 1.05rem; }

    .section { padding: 3.5rem 0; }
    .section.alt { background: var(--surface); }
    h2 { text-align: center; margin-bottom: 2rem; font-size: 1.6rem; }

    .grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 1.2rem; }
    .feature { background: var(--surface); border-radius: var(--radius); padding: 1.4rem; box-shadow: var(--shadow); }
    .alt .feature { background: var(--bg); box-shadow: none; }
    .icon { width: 46px; height: 46px; border-radius: 12px; background: var(--primary-soft); color: var(--primary); display: flex; align-items: center; justify-content: center; margin-bottom: 0.8rem; }
    .icon svg { width: 24px; height: 24px; fill: none; stroke: currentColor; stroke-width: 2; stroke-linecap: round; stroke-linejoin: round; }
    .feature p { color: var(--muted); margin: 0; }

    .steps { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 1.2rem; }
    .step { text-align: center; padding: 1rem; }
    .num { width: 42px; height: 42px; border-radius: 50%; background: var(--primary); color: #fff; display: flex; align-items: center; justify-content: center; margin: 0 auto 0.7rem; font-weight: 700; }
    .step p { color: var(--muted); margin: 0; }

    .roles { display: grid; grid-template-columns: repeat(auto-fit, minmax(220px, 1fr)); gap: 1rem; }
    .role { background: var(--surface); border-radius: var(--radius); padding: 1.1rem; box-shadow: var(--shadow); border-right: 4px solid var(--primary); }
    .role p { color: var(--muted); margin: 0; font-size: 0.95rem; }

    .trust { max-width: 760px; margin: 0 auto; padding: 0; list-style: none; display: grid; gap: 0.8rem; }
    .trust li { background: var(--bg); padding: 0.9rem 1.1rem; border-radius: var(--radius-sm); border-right: 4px solid var(--primary); }

    .final { background: var(--primary-soft); padding: 3rem 0; text-align: center; }
    .final h2 { margin-bottom: 1rem; }

    .foot { padding: 1.4rem 0; text-align: center; color: var(--muted); font-size: 0.9rem; }

    @media (max-width: 640px) {
      .links a:not(.btn) { display: none; }
      .hero { padding: 3rem 0; }
    }
  `,
})
export class Landing {
  features = [
    {
      title: 'ملف طبي موحّد',
      text: 'كل مريض له ملف واحد مربوط برقمه القومي، وبيتشاف من أي مستشفى مش من مستشفى واحدة بس.',
      icon: 'M14 3H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9zM14 3v6h6M9 13h6M9 17h6',
    },
    {
      title: 'ملخص طوارئ فوري',
      text: 'فصيلة الدم، الحساسية، الأمراض المزمنة، الأدوية الحالية، وجهة اتصال الطوارئ، في شاشة واحدة.',
      icon: 'M20.8 4.6a5.5 5.5 0 0 0-7.8 0L12 5.7l-1-1.1a5.5 5.5 0 0 0-7.8 7.8l1 1.1L12 21l7.8-7.5 1-1.1a5.5 5.5 0 0 0 0-7.8z',
    },
    {
      title: 'وصول طارئ مسجّل',
      text: 'لفتح الملف الكامل لازم الطبيب يكتب سبب، وبيتسجّل باسمه ووقته ومستشفاه.',
      icon: 'M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10z',
    },
    {
      title: 'سجل شفاف للمريض',
      text: 'المريض يشوف مين فتح ملفه ومتى وليه، ويوصله إيميل تنبيه عند أي دخول طارئ.',
      icon: 'M2 12s4-8 10-8 10 8 10 8-4 8-10 8-10-8-10-8zM12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6z',
    },
    {
      title: 'نتائج التحاليل والأشعة',
      text: 'المعمل يرفع النتيجة والملف مباشرة على ملف المريض، من غير ما يقدر يقرا بياناته الطبية.',
      icon: 'M14 3H6a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V9zM14 3v6h6M12 12v6M9 15h6',
    },
    {
      title: 'إدارة كل مستشفى',
      text: 'مدير المستشفى بيضيف الأطباء وموظفي الاستقبال والمعمل ويوقف أي حساب، ويراجع الدخول الطارئ لأطبائه.',
      icon: 'M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2M9 11a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM23 21v-2a4 4 0 0 0-3-3.9M16 3.1a4 4 0 0 1 0 7.8',
    },
  ];

  steps = [
    { title: 'التسجيل', text: 'الاستقبال أو الطبيب يسجّل المريض ببياناته الأساسية، ويوصله إيميل بكود التفعيل.' },
    { title: 'التفعيل', text: 'المريض يفعّل حسابه ويختار كلمة سر بنفسه، فمفيش موظف بيعرفها.' },
    { title: 'الاستخدام', text: 'الأطباء والمعامل يضيفوا السجلات والنتائج في ملف المريض.' },
    { title: 'الطوارئ', text: 'في الحالات الحرجة الطبيب يفتح الملف الكامل بسبب مسجّل، والمريض يتبلّغ.' },
  ];

  roles = [
    { name: 'المريض', text: 'يشوف ملفه وسجلاته ويحمّل ملفاته، ويراجع مين فتح ملفه.' },
    { name: 'الطبيب', text: 'يشوف الملخص، ويضيف السجلات، ويفتح الملف الكامل في الطوارئ.' },
    { name: 'المعمل', text: 'يرفع نتائج التحاليل والأشعة فقط، من غير قراءة أي بيانات.' },
    { name: 'موظف الاستقبال', text: 'يسجّل المرضى الجدد.' },
    { name: 'مدير المستشفى', text: 'يدير حسابات مستشفاه ويراجع الدخول الطارئ.' },
    { name: 'مدير النظام', text: 'يضيف المستشفيات ومديريها، من غير أي وصول للبيانات الطبية.' },
  ];

  trust = [
    'كل دخول لملف مريض بيتسجّل: مين، فين، إمتى، وليه.',
    'الدخول الطارئ بيحتاج سبب إجباري، وبيوصل المريض تنبيه بالإيميل.',
    'السجلات الطبية بتتحفظ ولا بتتحذف، والتصحيح بيتم بسجل جديد.',
    'كلمات السر مشفّرة، والحساب بيتقفل مؤقتاً بعد محاولات دخول فاشلة.',
    'الحساب الموقوف بيتقطع فوراً حتى لو معاه جلسة شغّالة.',
  ];
}