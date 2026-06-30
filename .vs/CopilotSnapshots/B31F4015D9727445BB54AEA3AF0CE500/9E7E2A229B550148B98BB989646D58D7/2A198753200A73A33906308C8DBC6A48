// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Theme toggle logic
(function(){
    function isDark(){
        return document.documentElement.classList.contains('theme-dark');
    }

    function applyTheme(theme){
        if(theme === 'dark'){
            document.documentElement.classList.add('theme-dark');
            try{ localStorage.setItem('theme','dark'); }catch(e){}
        } else {
            document.documentElement.classList.remove('theme-dark');
            try{ localStorage.setItem('theme','light'); }catch(e){}
        }
        updateButton();
    }

    function updateButton(){
        var btn = document.getElementById('themeToggle');
        if(!btn) return;
        var dark = isDark();
        btn.textContent = dark ? '淺色' : '深色';
        btn.title = dark ? '切換到淺色主題' : '切換到深色主題';
    }

    document.addEventListener('DOMContentLoaded', function(){
        var btn = document.getElementById('themeToggle');
        if(btn){
            btn.addEventListener('click', function(){
                applyTheme(isDark() ? 'light' : 'dark');
            });
        }
        // 初始化按鈕狀態
        updateButton();
    });
})();
