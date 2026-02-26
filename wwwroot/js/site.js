// ── Inbox Tabs ─────────────────────────────────────────────────────────────
document.querySelectorAll('.inbox-tab').forEach(tab => {
    tab.addEventListener('click', () => {
        const target = tab.dataset.tab;
        document.querySelectorAll('.inbox-tab').forEach(t => t.classList.remove('active'));
        document.querySelectorAll('.inbox-panel').forEach(p => p.classList.remove('active'));
        tab.classList.add('active');
        document.getElementById(target)?.classList.add('active');
    });
});

// ── Card Selector ───────────────────────────────────────────────────────────
document.querySelectorAll('.greeting-card-thumb').forEach(card => {
    card.addEventListener('click', () => {
        document.querySelectorAll('.greeting-card-thumb').forEach(c => c.classList.remove('selected'));
        card.classList.add('selected');
        const id = card.dataset.cardId;
        const input = document.getElementById('GreetingCardId');
        if (input) input.value = id;
        // Update preview
        const preview = document.getElementById('card-preview');
        if (preview) {
            preview.innerHTML = card.querySelector('.card-thumb-img').innerHTML;
        }
    });
});

// ── Category Filter ─────────────────────────────────────────────────────────
document.querySelectorAll('.filter-btn').forEach(btn => {
    btn.addEventListener('click', () => {
        const cat = btn.dataset.cat;
        document.querySelectorAll('.filter-btn').forEach(b => b.classList.remove('active'));
        btn.classList.add('active');
        document.querySelectorAll('.greeting-card-thumb').forEach(card => {
            if (!cat || card.dataset.category === cat) {
                card.style.display = '';
            } else {
                card.style.display = 'none';
            }
        });
    });
});

// ── Alert Auto Dismiss ──────────────────────────────────────────────────────
setTimeout(() => {
    document.querySelectorAll('.alert-success, .alert-error').forEach(el => {
        el.style.transition = 'opacity .5s';
        el.style.opacity = '0';
        setTimeout(() => el.remove(), 500);
    });
}, 3500);
