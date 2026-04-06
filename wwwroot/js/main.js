/* ─────────────────────────────────────────────────────────────────────────────
   main.js — nav scroll state, active section spy, mobile menu, scroll reveal
   ───────────────────────────────────────────────────────────────────────────── */

(function () {
  'use strict';

  // ── Nav scroll state ──────────────────────────────────────────────────────
  const nav = document.querySelector('.nav');

  function onScroll() {
    nav.classList.toggle('is-scrolled', window.scrollY > 10);
  }

  window.addEventListener('scroll', onScroll, { passive: true });
  onScroll();


  // ── Active section spy ────────────────────────────────────────────────────
  const sections = document.querySelectorAll('section[id]');
  const navLinks = document.querySelectorAll('.nav__link[href^="#"]');

  const sectionObserver = new IntersectionObserver(
    (entries) => {
      entries.forEach((entry) => {
        if (!entry.isIntersecting) return;
        const id = '#' + entry.target.id;
        navLinks.forEach((link) => {
          link.classList.toggle('is-active', link.getAttribute('href') === id);
        });
      });
    },
    { rootMargin: '-30% 0px -60% 0px', threshold: 0 }
  );

  sections.forEach((section) => sectionObserver.observe(section));


  // ── Mobile menu ───────────────────────────────────────────────────────────
  const toggle = document.querySelector('.nav__toggle');
  const mobileMenu = document.querySelector('.nav__mobile');

  if (toggle && mobileMenu) {
    toggle.addEventListener('click', () => {
      const expanded = toggle.getAttribute('aria-expanded') === 'true';
      toggle.setAttribute('aria-expanded', String(!expanded));
      mobileMenu.classList.toggle('is-open');
    });

    // Close on link click
    mobileMenu.querySelectorAll('a').forEach((link) => {
      link.addEventListener('click', () => {
        toggle.setAttribute('aria-expanded', 'false');
        mobileMenu.classList.remove('is-open');
      });
    });

    // Close on outside click
    document.addEventListener('click', (e) => {
      if (!nav.contains(e.target) && !mobileMenu.contains(e.target)) {
        toggle.setAttribute('aria-expanded', 'false');
        mobileMenu.classList.remove('is-open');
      }
    });
  }


  // ── Scroll reveal ─────────────────────────────────────────────────────────
  const revealEls = document.querySelectorAll('.reveal, .reveal-group');

  if (revealEls.length) {
    const revealObserver = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            entry.target.classList.add('is-visible');
            revealObserver.unobserve(entry.target);
          }
        });
      },
      { threshold: 0.1 }
    );

    revealEls.forEach((el) => revealObserver.observe(el));
  }


  // ── Recommendations carousel ──────────────────────────────────────────────
  const carousel = document.querySelector('.rec-carousel');
  if (carousel) {
    const cards   = Array.from(carousel.querySelectorAll('.rec-card'));
    const dots    = Array.from(document.querySelectorAll('.rec-nav__dot'));
    const prevBtn = document.querySelector('.rec-nav__btn--prev');
    const nextBtn = document.querySelector('.rec-nav__btn--next');
    let current   = 0;

    function goTo(index) {
      current = Math.max(0, Math.min(index, cards.length - 1));
      carousel.scrollTo({ left: cards[current].offsetLeft, behavior: 'smooth' });
      dots.forEach((d, i) => {
        d.classList.toggle('is-active', i === current);
        d.setAttribute('aria-selected', String(i === current));
      });
      if (prevBtn) prevBtn.disabled = current === 0;
      if (nextBtn) nextBtn.disabled = current === cards.length - 1;
    }

    prevBtn?.addEventListener('click', () => goTo(current - 1));
    nextBtn?.addEventListener('click', () => goTo(current + 1));
    dots.forEach((dot, i) => dot.addEventListener('click', () => goTo(i)));

    // Sync dot on manual swipe/scroll
    carousel.addEventListener('scrollend', () => {
      const scrollLeft = carousel.scrollLeft;
      const closest = cards.reduce((best, card, i) =>
        Math.abs(card.offsetLeft - scrollLeft) < Math.abs(cards[best].offsetLeft - scrollLeft) ? i : best, 0);
      if (closest !== current) goTo(closest);
    });

    goTo(0);
  }

  // ── Recommendation translate toggle ───────────────────────────────────────
  document.querySelectorAll('.rec-card__translate-btn').forEach((btn) => {
    btn.addEventListener('click', () => {
      const card = btn.closest('.rec-card');
      const quoteEl = card.querySelector('.rec-card__quote');
      const isTranslated = btn.dataset.state === 'translated';

      quoteEl.textContent = isTranslated ? btn.dataset.original : btn.dataset.translation;
      btn.dataset.state = isTranslated ? '' : 'translated';
      btn.textContent = isTranslated ? 'Translate to English' : 'Show original';
    });
  });

}());
