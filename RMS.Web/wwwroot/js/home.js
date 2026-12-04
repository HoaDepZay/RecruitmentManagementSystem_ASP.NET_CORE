/**
 * NexusTalent Client Home Interactions
 * Modular JS for Best Jobs filter/pagination, Attractive Jobs tabs, and Top Brands filter.
 */
(function () {
    'use strict';

    window.initHomeGridFilters = function () {
        // 1. Best Jobs Quick Filter + Pagination
        const bestSection = document.getElementById('best-jobs-section');
        if (bestSection) {
            const cards = Array.from(bestSection.querySelectorAll('[data-best-card]'));
            const chips = Array.from(bestSection.querySelectorAll('[data-best-filter]'));
            const prevBtn = document.getElementById('best-prev-btn');
            const nextBtn = document.getElementById('best-next-btn');
            const pageText = document.getElementById('best-page-indicator');
            const emptyBox = document.getElementById('best-empty-state');

            let activeFilter = 'ALL';
            let currentPage = 1;
            const pageSize = 12;

            function renderBestJobs() {
                const matched = cards.filter(card => {
                    if (activeFilter === 'ALL') return true;
                    if (activeFilter === 'HIGH_SALARY') {
                        return parseFloat(card.dataset.salaryMax || '0') >= 30000000;
                    }
                    if (activeFilter === 'REMOTE') {
                        return (card.dataset.jobType || '').toUpperCase() === 'REMOTE' ||
                               (card.dataset.locCode || '').toUpperCase() === 'REMOTE';
                    }
                    return (card.dataset.locCode || '').toUpperCase() === activeFilter;
                });

                const totalPages = Math.max(1, Math.ceil(matched.length / pageSize));
                if (currentPage > totalPages) currentPage = totalPages;

                const start = (currentPage - 1) * pageSize;
                const end = start + pageSize;

                cards.forEach(c => c.classList.add('hidden'));
                matched.slice(start, end).forEach(c => c.classList.remove('hidden'));

                if (emptyBox) {
                    emptyBox.classList.toggle('hidden', matched.length > 0);
                }
                if (pageText) {
                    pageText.textContent = `${currentPage} / ${totalPages} trang`;
                }
                if (prevBtn) prevBtn.disabled = currentPage <= 1;
                if (nextBtn) nextBtn.disabled = currentPage >= totalPages;
            }

            chips.forEach(chip => {
                chip.addEventListener('click', () => {
                    activeFilter = chip.dataset.bestFilter || 'ALL';
                    currentPage = 1;
                    chips.forEach(c => {
                        const active = c === chip;
                        c.classList.toggle('bg-[#00b14f]', active);
                        c.classList.toggle('text-white', active);
                        c.classList.toggle('border-[#00b14f]', active);
                        c.classList.toggle('bg-slate-100', !active);
                        c.classList.toggle('text-slate-700', !active);
                        c.classList.toggle('border-transparent', !active);
                    });
                    renderBestJobs();
                });
            });

            if (prevBtn) prevBtn.addEventListener('click', () => { if (currentPage > 1) { currentPage--; renderBestJobs(); } });
            if (nextBtn) nextBtn.addEventListener('click', () => { currentPage++; renderBestJobs(); });

            renderBestJobs();
        }

        // 2. Attractive Jobs Industry Tabs
        const attrSection = document.getElementById('attractive-jobs-section');
        if (attrSection) {
            const attrCards = Array.from(attrSection.querySelectorAll('[data-attr-card]'));
            const attrTabs = Array.from(attrSection.querySelectorAll('[data-attr-cat]'));

            function filterAttractive(catId) {
                let shown = 0;
                attrCards.forEach(card => {
                    const cats = (card.dataset.cats || '').split(',');
                    const match = catId === 'ALL' || cats.includes(catId);
                    if (match && shown < 8) {
                        card.classList.remove('hidden');
                        shown++;
                    } else {
                        card.classList.add('hidden');
                    }
                });
            }

            attrTabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    attrTabs.forEach(t => {
                        const isSelf = t === tab;
                        t.classList.toggle('bg-[#00b14f]', isSelf);
                        t.classList.toggle('text-white', isSelf);
                        t.classList.toggle('bg-slate-100', !isSelf);
                        t.classList.toggle('text-slate-700', !isSelf);
                    });
                    filterAttractive(tab.dataset.attrCat || 'ALL');
                });
            });

            filterAttractive('ALL');
        }

        // 3. Top Brands Industry Tabs
        const brandSection = document.getElementById('top-brands-section');
        if (brandSection) {
            const brandCards = Array.from(brandSection.querySelectorAll('[data-brand-card]'));
            const brandTabs = Array.from(brandSection.querySelectorAll('[data-brand-industry]'));

            function filterBrands(industry) {
                let shown = 0;
                brandCards.forEach(card => {
                    const match = industry === 'ALL' || (card.dataset.industry || '') === industry;
                    if (match && shown < 9) {
                        card.classList.remove('hidden');
                        shown++;
                    } else {
                        card.classList.add('hidden');
                    }
                });
            }

            brandTabs.forEach(tab => {
                tab.addEventListener('click', () => {
                    brandTabs.forEach(t => {
                        const isSelf = t === tab;
                        t.classList.toggle('bg-amber-600', isSelf);
                        t.classList.toggle('text-white', isSelf);
                        t.classList.toggle('border-amber-600', isSelf);
                        t.classList.toggle('bg-white', !isSelf);
                        t.classList.toggle('text-slate-700', !isSelf);
                        t.classList.toggle('border-slate-200', !isSelf);
                    });
                    filterBrands(tab.dataset.brandIndustry || 'ALL');
                });
            });

            filterBrands('ALL');
        }
    };

    document.addEventListener('DOMContentLoaded', window.initHomeGridFilters);
})();
