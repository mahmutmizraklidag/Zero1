document.addEventListener("DOMContentLoaded", function() {
    const heroSwiperEl = document.querySelector("#section-hero .hero-swiper");

    if (heroSwiperEl) {
        new Swiper(heroSwiperEl, {
            autoplay: {
                delay: 3000,
                disableOnInteraction: false
            },
            effect: "slide",
            slidesPerView: 1,
            loop: true,
            speed: 1200,
            mousewheel: false,
            watchSlidesProgress: true,
            parallax: true,
            spaceBetween: -1,
            pagination: {
                el: "#section-hero .swiper-pagination",
                type: "fraction"
            },
            navigation: {
                nextEl: "#section-hero .swiper-button-next",
                prevEl: "#section-hero .swiper-button-prev"
            }
        });
    }
});