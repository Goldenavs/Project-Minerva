document.addEventListener("DOMContentLoaded", function () {
    const dynamicTextElement = document.getElementById("dynamic-hero-text");
    if (!dynamicTextElement) return;

    const words = ["Knowledge", "Stories", "Possibilities", "Adventures", "Worlds"];
    let currentIndex = 0;

    setInterval(() => {
        // Fade out
        dynamicTextElement.style.opacity = 0;

        setTimeout(() => {
            // Change word while invisible
            currentIndex = (currentIndex + 1) % words.length;
            dynamicTextElement.innerHTML = `<em>${words[currentIndex]}</em>`;

            // Fade back in
            dynamicTextElement.style.opacity = 1;
        }, 500); // Wait for the 0.5s CSS transition to finish fading out
    }, 3000); // Change word every 3 seconds

    // --- Stats Accordion Auto-Play ---
    const statsCards = document.querySelectorAll('#hero-stats-accordion .stat-card');
    if (statsCards.length === 0) return;

    let currentAccordionIndex = 0;
    let accordionInterval;

    const activateCard = (index) => {
        statsCards.forEach(c => c.classList.remove('active'));
        statsCards[index].classList.add('active');
    };

    const startAccordionAutoPlay = () => {
        if (window.innerWidth < 992) return;

        // Clear any existing interval to prevent overlap
        clearInterval(accordionInterval);
        accordionInterval = setInterval(() => {
            currentAccordionIndex = (currentAccordionIndex + 1) % statsCards.length;
            activateCard(currentAccordionIndex);
        }, 3500); // Change every 3.5 seconds
    };

    const stopAccordionAutoPlay = () => {
        clearInterval(accordionInterval);
    };

    // Initialize auto-play
    startAccordionAutoPlay();

    // Hover interactions: Manage interval on the parent row to prevent flickering
    const statsRow = document.getElementById('hero-stats-accordion');

    if (statsRow) {
        statsRow.addEventListener('mouseenter', () => {
            if (window.innerWidth < 992) return;
            stopAccordionAutoPlay();
        });

        statsRow.addEventListener('mouseleave', () => {
            if (window.innerWidth < 992) return;
            startAccordionAutoPlay();
        });
    }

    statsCards.forEach((card, index) => {
        card.addEventListener('mouseenter', () => {
            if (window.innerWidth < 992) return;
            // Idempotent activation: won't flicker if called repeatedly
            if (!card.classList.contains('active')) {
                currentAccordionIndex = index;
                activateCard(currentAccordionIndex);
            }
        });
    });

    // Handle window resize gracefully
    window.addEventListener('resize', () => {
        if (window.innerWidth < 992) {
            stopAccordionAutoPlay();
        } else {
            startAccordionAutoPlay();
        }
    });

    // --- Scroll Reveal Animations & Micro-Interactions ---
    const observerOptions = {
        root: null,
        rootMargin: '0px',
        threshold: 0.15
    };

    const revealObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('reveal-visible');
                observer.unobserve(entry.target); // Only animate once
            }
        });
    }, observerOptions);

    const revealItems = document.querySelectorAll('.bento-item, .reveal-item');
    revealItems.forEach((item, idx) => {
        // Add staggered transition delays via inline style so they load sequentially
        item.style.transitionDelay = `${(idx % 4) * 0.15}s`;
        revealObserver.observe(item);
    });
});