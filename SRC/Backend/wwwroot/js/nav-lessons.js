/**
 * nav-lessons.js — ניווט קדימה/אחורה בין שיעורים
 * מיפוי לפי ContentPath (lessons/UnitX/lessonX_Y.html)
 */
(function() {
    const BASE = '/lessons';
    const SIM = '/simulators';
    const SEQ = [
        'Unit1/lesson1_1.html','Unit1/lesson1_2.html','Unit1/lesson1_3.html',
        'Unit2/lesson2_0.html','Unit2/lesson2_1.html','Unit2/lesson2_2.html','Unit2/lesson2_3.html','Unit2/lesson2_4.html','Unit2/lesson2_5.html',
        'layout_sandbox.html',
        'Unit3/lesson3_1.html','Unit3/lesson3_2.html','Unit3/lesson3_3.html','Unit3/lesson3_4.html',
        'styles_resources_simulator.html',
        'Unit4/lesson4_1.html','Unit4/lesson4_2.html','Unit4/lesson4_3.html','Unit4/lesson4_4.html',
        'binding_simulator.html','converter_simulator.html','validation_simulator.html','data_binding_summary_simulator.html',
        'Unit5/lesson5_1.html','Unit5/lesson5_2.html','Unit5/lesson5_3.html','Unit5/lesson5_4.html',
        'mvvm_simulator.html',
        'Unit6/lesson6_1.html','Unit6/lesson6_2.html','Unit6/lesson6_3.html','Unit6/lesson6_4.html',
        'Unit7/lesson7_1.html','Unit7/lesson7_2.html','Unit7/lesson7_3.html',
        'Unit8/lesson8_1.html','Unit8/lesson8_2.html','Unit8/lesson8_3.html','Unit8/lesson8_4.html'
    ];
    const paths = SEQ.map(p => p.startsWith('Unit') ? BASE + '/' + p : SIM + '/' + p);
    const fname = location.pathname.split('/').pop() || '';
    let cur = SEQ.findIndex(p => p.endsWith(fname));

    window.navPrev = function() {
        if (cur > 0) location.href = paths[cur - 1];
    };
    window.navNext = function() {
        if (cur >= 0 && cur < paths.length - 1) location.href = paths[cur + 1];
        else if (typeof completeLesson === 'function') completeLesson();
    };
    window.NAV_HAS_PREV = cur > 0;
    window.NAV_HAS_NEXT = cur >= 0 && cur < paths.length - 1;
})();
